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

    public Task<Employee?> GetEmployeeByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _employees.GetByIdAsync(id, cancellationToken);

    public async Task<Employee> AddEmployeeAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        if (await _employees.GetByEmailAsync(employee.Email, cancellationToken) is not null)
            throw new InvalidOperationException("An employee with this email already exists.");
        return await _employees.AddAsync(employee, cancellationToken);
    }

    public async Task UpdateEmployeeAsync(Guid id, string firstName, string lastName, string email, Guid departmentId,
        EmployeeManagement.Domain.ValueObjects.Compensation compensation,
        EmployeeManagement.Domain.ValueObjects.Address? address = null, CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Employee '{id}' was not found.");
        var existingEmail = await _employees.GetByEmailAsync(email, cancellationToken);
        if (existingEmail is not null && existingEmail.Id != id)
            throw new InvalidOperationException("An employee with this email already exists.");
        employee.UpdateDetails(firstName, lastName, email, departmentId, compensation, address);
        await _employees.UpdateAsync(employee, cancellationToken);
    }

    public async Task<bool> DeleteEmployeeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (await _employees.GetByIdAsync(id, cancellationToken) is null) return false;
        await _employees.DeleteAsync(id, cancellationToken);
        return true;
    }

    public Task<(IReadOnlyList<Employee> Items, int TotalCount)> GetEmployeesPageAsync(
        string? searchText, Guid? departmentId, int page, int pageSize, CancellationToken cancellationToken = default) =>
        _employees.GetPageAsync(searchText, departmentId, page, pageSize, cancellationToken);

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
