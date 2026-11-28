using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.ValueObjects;
using EmployeeManagement.Infrastructure.Repositories;
using EmployeeManagement.Services.Implementations;
using EmployeeManagement.Services.Practice;

namespace EmployeeManagement.Tests;

public class WeekOneTests
{
    private static readonly Guid EngineeringId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid PeopleId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static Employee Employee(string first, string last, Guid? departmentId = null) =>
        new(first, last, $"{first.ToLowerInvariant()}@example.com", departmentId ?? EngineeringId, new Compensation(100m));

    [Fact]
    public void Employee_StoresNameAndValidatesRequiredFields()
    {
        var employee = Employee(" Alice ", " Smith ");

        Assert.Equal("Alice Smith", employee.FullName);
        Assert.Throws<ArgumentException>(() => new Employee(" ", "Smith", "a@example.com", EngineeringId, new Compensation(100m)));
    }

    [Fact]
    public void Manager_InheritsEmployeeAndOverridesDisplayLabel()
    {
        Employee manager = new Manager("Sam", "Lee", "sam@example.com", EngineeringId, new Compensation(100m));

        Assert.Equal(EmployeeRole.Manager, manager.Role);
        Assert.Equal("Manager: Sam Lee", manager.GetDisplayLabel());
    }

    [Fact]
    public async Task InMemoryRepository_AddsAndFindsEmployees()
    {
        var repository = new InMemoryEmployeeRepository();
        var employee = Employee("Alice", "Smith");

        await repository.AddAsync(employee);

        Assert.Same(employee, await repository.GetByIdAsync(employee.Id));
        Assert.Single(await repository.GetAllAsync());
    }

    [Fact]
    public async Task EmployeeRepository_FiltersByDepartment()
    {
        var repository = new InMemoryEmployeeRepository();
        await repository.AddAsync(Employee("Alice", "Smith", EngineeringId));
        await repository.AddAsync(Employee("Pam", "Beesly", PeopleId));

        var result = await repository.GetByDepartmentIdAsync(EngineeringId);

        Assert.Single(result);
        Assert.Equal("Alice Smith", result[0].FullName);
    }

    private static Employee[] SampleEmployees() => new[]
        {
            Employee("Bob", "Jones", EngineeringId),
            Employee("Alice", "Smith", EngineeringId),
            Employee("Pam", "Beesly", PeopleId)
        };

    [Fact]
    public void LinqExercises_FiltersByDepartment()
    {
        Assert.Equal(2, LinqExercises.FilterByDepartment(SampleEmployees(), EngineeringId).Count);
    }

    [Fact]
    public void LinqExercises_ProjectsDisplayLabels()
    {
        var labels = LinqExercises.ProjectDisplayLabels(new Employee[]
        {
            Employee("Alice", "Smith"),
            new Manager("Sam", "Lee", "sam@example.com", EngineeringId, new Compensation(100m))
        });

        Assert.Equal(new[] { "Alice Smith (Staff)", "Manager: Sam Lee" }, labels);
    }

    [Fact]
    public void LinqExercises_SortsByLastNameThenFirstName()
    {
        Assert.Equal("Pam Beesly", LinqExercises.SortByName(SampleEmployees())[0].FullName);
    }

    [Fact]
    public void LinqExercises_GroupsAndCountsByDepartment()
    {
        var counts = LinqExercises.CountByDepartment(SampleEmployees());

        Assert.Equal(2, counts[EngineeringId]);
        Assert.Equal(1, counts[PeopleId]);
    }

    [Fact]
    public void LinqExercises_SearchIsCaseInsensitive()
    {
        Assert.Single(LinqExercises.SearchByName(SampleEmployees(), "smith"));
    }

    [Fact]
    public void LinqExercises_ReturnsSortedDistinctDepartmentIds()
    {
        Assert.Equal(new[] { EngineeringId, PeopleId }, LinqExercises.GetDistinctDepartmentIds(SampleEmployees()));
    }

    [Fact]
    public void LinqExercises_AnyAndAllShortCircuitQueries()
    {
        var employees = SampleEmployees();

        Assert.True(LinqExercises.HasEmployeesInDepartment(employees, EngineeringId));
        Assert.False(LinqExercises.HasEmployeesInDepartment(employees, Guid.Empty));
        Assert.True(LinqExercises.AllHaveEmailDomain(employees, "@example.com"));
        Assert.False(LinqExercises.AllHaveEmailDomain(employees, "other.com"));
        Assert.True(LinqExercises.AllHaveEmailDomain(Array.Empty<Employee>(), "example.com"));
    }

    [Fact]
    public async Task EmployeeService_ProcessesEmployeesAndHonorsCancellation()
    {
        var repository = new InMemoryEmployeeRepository();
        await repository.AddAsync(Employee("Alice", "Smith"));
        var service = new EmployeeService(repository);

        Assert.Equal(1, await service.ProcessEmployeesAsync());

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.ProcessEmployeesAsync(cancellationToken: cancellation.Token));
    }

    [Fact]
    public void LeetCode_ConcatenationOfArray()
    {
        Assert.Equal(new[] { 1, 2, 1, 1, 2, 1 }, LeetCodeWeek1.GetConcatenation(new[] { 1, 2, 1 }));
        Assert.Empty(LeetCodeWeek1.GetConcatenation(Array.Empty<int>()));
        Assert.Equal(new[] { 4, 4 }, LeetCodeWeek1.GetConcatenation(new[] { 4 }));
    }

    [Fact]
    public void LeetCode_NumberOfSteps()
    {
        Assert.Equal(6, LeetCodeWeek1.NumberOfSteps(14));
        Assert.Equal(0, LeetCodeWeek1.NumberOfSteps(0));
        Assert.Equal(4, LeetCodeWeek1.NumberOfSteps(8));
    }

    [Fact]
    public void LeetCode_ContainsDuplicate()
    {
        Assert.True(LeetCodeWeek1.ContainsDuplicate(new[] { 1, 2, 3, 1 }));
        Assert.False(LeetCodeWeek1.ContainsDuplicate(new[] { 1, 2, 3 }));
    }

    [Fact]
    public void LeetCode_MaxProfit()
    {
        Assert.Equal(5, LeetCodeWeek1.MaxProfit(new[] { 7, 1, 5, 3, 6, 4 }));
        Assert.Equal(0, LeetCodeWeek1.MaxProfit(new[] { 7, 6, 4, 3, 1 }));
        Assert.Equal(0, LeetCodeWeek1.MaxProfit(Array.Empty<int>()));
    }

    [Fact]
    public void LeetCode_IsAnagram()
    {
        Assert.True(LeetCodeWeek1.IsAnagram("anagram", "nagaram"));
        Assert.False(LeetCodeWeek1.IsAnagram("rat", "car"));
    }
}
