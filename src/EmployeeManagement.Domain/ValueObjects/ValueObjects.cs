namespace EmployeeManagement.Domain.ValueObjects;

/// <summary>A record reference type used to demonstrate value-based equality.</summary>
public record Address(string City, string Country = "USA");

/// <summary>A small immutable value type for salary data.</summary>
public readonly record struct Compensation(decimal BaseSalary, string Currency = "USD");
