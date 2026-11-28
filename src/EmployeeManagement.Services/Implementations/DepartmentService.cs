using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Services.Interfaces;

namespace EmployeeManagement.Services.Implementations;

public sealed class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departments;
    private readonly IEmployeeRepository _employees;

    public DepartmentService(IDepartmentRepository departments, IEmployeeRepository employees)
    {
        _departments = departments ?? throw new ArgumentNullException(nameof(departments));
        _employees = employees ?? throw new ArgumentNullException(nameof(employees));
    }

    public Task<IReadOnlyList<Department>> GetDepartmentsAsync(CancellationToken cancellationToken = default) =>
        _departments.GetAllAsync(cancellationToken);

    public async Task<bool> DepartmentExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _departments.GetByIdAsync(id, cancellationToken) is not null;

    public async Task<IReadOnlyList<(string DepartmentName, int EmployeeCount)>> GetEmployeeCountsAsync(
        CancellationToken cancellationToken = default)
    {
        var departments = await _departments.GetAllAsync(cancellationToken);
        var employeesByDepartment = (await _employees.GetAllAsync(cancellationToken))
            .GroupBy(employee => employee.DepartmentId)
            .ToDictionary(group => group.Key, group => group.Count());

        return departments
            .OrderBy(department => department.Name)
            .Select(department => (
                department.Name,
                employeesByDepartment.GetValueOrDefault(department.Id)))
            .ToList();
    }
}
