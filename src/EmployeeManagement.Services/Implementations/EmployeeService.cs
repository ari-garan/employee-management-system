using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Services.Interfaces;

namespace EmployeeManagement.Services.Implementations;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employees;

    public EmployeeService(IEmployeeRepository employees) =>
        _employees = employees ?? throw new ArgumentNullException(nameof(employees));

    public async Task<IReadOnlyList<Employee>> GetEmployeesAsync(CancellationToken cancellationToken = default)
    {
        var employees = await _employees.GetAllAsync(cancellationToken);
        return employees.OrderBy(employee => employee.LastName).ThenBy(employee => employee.FirstName).ToList();
    }

    public Task<Employee> AddEmployeeAsync(Employee employee, CancellationToken cancellationToken = default) =>
        _employees.AddAsync(employee, cancellationToken);

    public async Task<IReadOnlyList<Employee>> SearchEmployeesAsync(string searchText, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchText);
        var employees = await _employees.GetAllAsync(cancellationToken);
        return employees
            .Where(employee => employee.FullName.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(employee => employee.LastName)
            .ToList();
    }

    /// <summary>Demonstrates async work and cancellation without adding an external service dependency.</summary>
    public async Task<int> ProcessEmployeesAsync(
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var employees = await GetEmployeesAsync(cancellationToken);
        var processed = 0;

        foreach (var employee in employees)
        {
            await Task.Delay(25, cancellationToken);
            processed++;
            progress?.Report($"Processed {employee.FullName}");
        }

        return processed;
    }
}
