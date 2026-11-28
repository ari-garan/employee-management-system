using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Services.Interfaces;

public interface IEmployeeService
{
    Task<IReadOnlyList<Employee>> GetEmployeesAsync(CancellationToken cancellationToken = default);
    Task<Employee> AddEmployeeAsync(Employee employee, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Employee>> SearchEmployeesAsync(string searchText, CancellationToken cancellationToken = default);
    Task<int> ProcessEmployeesAsync(IProgress<string>? progress = null, CancellationToken cancellationToken = default);
}

public interface IDepartmentService
{
    Task<IReadOnlyList<Department>> GetDepartmentsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string DepartmentName, int EmployeeCount)>> GetEmployeeCountsAsync(CancellationToken cancellationToken = default);
}
