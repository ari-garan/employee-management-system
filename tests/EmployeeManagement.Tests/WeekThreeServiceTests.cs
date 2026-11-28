using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;
using EmployeeManagement.Infrastructure.Repositories;
using EmployeeManagement.Services.Implementations;

namespace EmployeeManagement.Tests;

public sealed class WeekThreeServiceTests
{
    private static Employee CreateEmployee(string firstName, string lastName, string email) =>
        new(firstName, lastName, email, Guid.Parse("11111111-1111-1111-1111-111111111111"), new Compensation(80_000m));

    [Fact]
    public async Task EmployeeService_AddRejectsDuplicateEmailIgnoringCase()
    {
        var repository = new InMemoryEmployeeRepository();
        var service = new EmployeeService(repository);
        await service.AddEmployeeAsync(CreateEmployee("Alex", "Rivera", "alex@example.com"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AddEmployeeAsync(CreateEmployee("Alex", "Rivera", "ALEX@example.com")));

        Assert.Equal("An employee with this email already exists.", exception.Message);
        Assert.Single(await service.GetEmployeesAsync());
    }

    [Fact]
    public async Task EmployeeService_UpdateRejectsEmailOwnedByAnotherEmployee()
    {
        var repository = new InMemoryEmployeeRepository();
        var first = await repository.AddAsync(CreateEmployee("Alex", "Rivera", "alex@example.com"));
        var second = await repository.AddAsync(CreateEmployee("Jordan", "Lee", "jordan@example.com"));
        var service = new EmployeeService(repository);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateEmployeeAsync(
            second.Id, "Jordan", "Lee", "ALEX@example.com", second.DepartmentId, second.Compensation));

        var unchanged = await service.GetEmployeeByIdAsync(second.Id);
        Assert.Equal("jordan@example.com", unchanged!.Email);
        Assert.Equal("alex@example.com", first.Email);
    }

    [Fact]
    public async Task EmployeeService_DeleteReportsWhetherAnEmployeeExisted()
    {
        var repository = new InMemoryEmployeeRepository();
        var employee = await repository.AddAsync(CreateEmployee("Alex", "Rivera", "alex@example.com"));
        var service = new EmployeeService(repository);

        Assert.True(await service.DeleteEmployeeAsync(employee.Id));
        Assert.False(await service.DeleteEmployeeAsync(employee.Id));
    }
}
