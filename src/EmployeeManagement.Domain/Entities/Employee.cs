using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Domain.Entities;

/// <summary>A small employee model for practicing classes, properties, and validation.</summary>
public class Employee : BaseEntity
{
    public string FirstName { get; }
    public string LastName { get; }
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; }
    public Guid DepartmentId { get; }
    public EmployeeRole Role { get; protected set; }
    public Compensation Compensation { get; }
    public Address? Address { get; }

    public Employee(
        string firstName,
        string lastName,
        string email,
        Guid departmentId,
        Compensation compensation,
        Address? address = null)
    {
        if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentException("First name is required.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("Last name is required.", nameof(lastName));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) throw new ArgumentException("A valid email is required.", nameof(email));
        if (departmentId == Guid.Empty) throw new ArgumentException("Department ID is required.", nameof(departmentId));

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim();
        DepartmentId = departmentId;
        Compensation = compensation;
        Address = address;
        Role = EmployeeRole.Staff;
    }

    public virtual string GetDisplayLabel() => $"{FullName} ({Role})";

}
