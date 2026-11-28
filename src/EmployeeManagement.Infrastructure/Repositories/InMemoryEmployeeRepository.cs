using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.Infrastructure.Repositories;

public sealed class InMemoryEmployeeRepository : InMemoryRepository<Employee>, IEmployeeRepository
{
    public Task<IReadOnlyList<Employee>> GetByDepartmentIdAsync(Guid departmentId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<Employee> employees = Storage.Values
            .Where(employee => employee.DepartmentId == departmentId)
            .OrderBy(employee => employee.LastName)
            .ThenBy(employee => employee.FirstName)
            .ToList();
        return Task.FromResult(employees);
    }
}
