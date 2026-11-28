using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Infrastructure.Data;

/// <summary>Adds a small deterministic sample dataset for the console app.</summary>
public static class DataSeeder
{
    public static async Task SeedAsync(
        IDepartmentRepository departments,
        IEmployeeRepository employees,
        CancellationToken cancellationToken = default)
    {
        if ((await departments.GetAllAsync(cancellationToken)).Count > 0) return;

        var engineering = new Department("Engineering", DepartmentCode.Engineering);
        var people = new Department("People", DepartmentCode.People);
        await departments.AddAsync(engineering, cancellationToken);
        await departments.AddAsync(people, cancellationToken);

        await employees.AddAsync(new Manager("Sarah", "Connor", "sarah@example.com", engineering.Id,
            new Compensation(145_000m), new Address("Austin")), cancellationToken);
        await employees.AddAsync(new Employee("Alice", "Smith", "alice@example.com", engineering.Id,
            new Compensation(120_000m)), cancellationToken);
        await employees.AddAsync(new Employee("Bob", "Jones", "bob@example.com", engineering.Id,
            new Compensation(92_000m)), cancellationToken);
        await employees.AddAsync(new Employee("Pam", "Beesly", "pam@example.com", people.Id,
            new Compensation(68_000m)), cancellationToken);
    }
}
