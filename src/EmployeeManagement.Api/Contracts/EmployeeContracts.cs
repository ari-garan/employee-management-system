using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Api.Contracts;

public sealed class EmployeeWriteRequest
{
    [Required, StringLength(80, MinimumLength = 1)]
    public string FirstName { get; init; } = string.Empty;

    [Required, StringLength(80, MinimumLength = 1)]
    public string LastName { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = string.Empty;

    [Required]
    public Guid DepartmentId { get; init; }

    [Range(typeof(decimal), "0", "1000000000")]
    public decimal BaseSalary { get; init; }

    [Required, RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "Currency must be a three-letter code.")]
    public string Currency { get; init; } = "USD";

    public EmployeeRole Role { get; init; } = EmployeeRole.Staff;

    [StringLength(100)]
    public string? City { get; init; }

    [StringLength(100)]
    public string? Country { get; init; }

    public Employee ToDomain() => Role switch
    {
        EmployeeRole.Staff => new Employee(FirstName, LastName, Email, DepartmentId,
            new Compensation(BaseSalary, Currency.Trim().ToUpperInvariant()), ToAddress()),
        EmployeeRole.Manager => new Manager(FirstName, LastName, Email, DepartmentId,
            new Compensation(BaseSalary, Currency.Trim().ToUpperInvariant()), ToAddress()),
        _ => throw new ArgumentException("Role must be Staff or Manager.", nameof(Role))
    };

    public Address? ToAddress() => string.IsNullOrWhiteSpace(City) && string.IsNullOrWhiteSpace(Country)
        ? null
        : new Address(City?.Trim() ?? string.Empty, Country?.Trim() ?? "USA");
}

public sealed record EmployeeResponse(
    Guid Id, string FirstName, string LastName, string FullName, string Email,
    Guid DepartmentId, EmployeeRole Role, decimal BaseSalary, string Currency, Address? Address)
{
    public static EmployeeResponse From(Employee employee) => new(
        employee.Id, employee.FirstName, employee.LastName, employee.FullName, employee.Email,
        employee.DepartmentId, employee.Role, employee.Compensation.BaseSalary,
        employee.Compensation.Currency, employee.Address);
}

public interface IEmployeeResponseMapper
{
    EmployeeResponse Map(Employee employee);
}

/// <summary>A stateless API-boundary mapper registered as transient.</summary>
public sealed class EmployeeResponseMapper : IEmployeeResponseMapper
{
    public EmployeeResponse Map(Employee employee) => EmployeeResponse.From(employee);
}

public sealed record PageResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);
