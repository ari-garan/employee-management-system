using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Services.Interfaces;

public interface IEmployeeService
{
    Task<IReadOnlyList<Employee>> GetEmployeesAsync(CancellationToken cancellationToken = default);
    Task<Employee?> GetEmployeeByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Employee> AddEmployeeAsync(Employee employee, CancellationToken cancellationToken = default);
    Task UpdateEmployeeAsync(Guid id, string firstName, string lastName, string email, Guid departmentId,
        EmployeeManagement.Domain.ValueObjects.Compensation compensation,
        EmployeeManagement.Domain.ValueObjects.Address? address = null, CancellationToken cancellationToken = default);
    Task<bool> DeleteEmployeeAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Employee> Items, int TotalCount)> GetEmployeesPageAsync(
        string? searchText, Guid? departmentId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Employee>> SearchEmployeesAsync(string searchText, CancellationToken cancellationToken = default);
    Task<int> ProcessEmployeesAsync(IProgress<string>? progress = null, CancellationToken cancellationToken = default);
}

public interface IDepartmentService
{
    Task<IReadOnlyList<Department>> GetDepartmentsAsync(CancellationToken cancellationToken = default);
    Task<bool> DepartmentExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string DepartmentName, int EmployeeCount)>> GetEmployeeCountsAsync(CancellationToken cancellationToken = default);
}
