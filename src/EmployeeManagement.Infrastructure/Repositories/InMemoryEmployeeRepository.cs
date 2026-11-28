using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.Infrastructure.Repositories;

public sealed class InMemoryEmployeeRepository : InMemoryRepository<Employee>, IEmployeeRepository
{
    public async Task<Employee?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        (await GetAllAsync(cancellationToken)).FirstOrDefault(employee =>
            string.Equals(employee.Email, email, StringComparison.OrdinalIgnoreCase));

    public async Task<(IReadOnlyList<Employee> Items, int TotalCount)> GetPageAsync(
        string? searchText, Guid? departmentId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = (await GetAllAsync(cancellationToken)).AsEnumerable();
        if (!string.IsNullOrWhiteSpace(searchText))
            query = query.Where(employee => employee.FullName.Contains(searchText, StringComparison.OrdinalIgnoreCase));
        if (departmentId is not null)
            query = query.Where(employee => employee.DepartmentId == departmentId.Value);

        var ordered = query.OrderBy(employee => employee.LastName)
            .ThenBy(employee => employee.FirstName)
            .ThenBy(employee => employee.Id.ToString(), StringComparer.Ordinal);
        var count = ordered.Count();
        return (ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList(), count);
    }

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
