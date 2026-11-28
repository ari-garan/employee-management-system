using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Domain.Entities;

/// <summary>A small derived type used to demonstrate inheritance and overriding.</summary>
public sealed class Manager : Employee
{
    public Manager(
        string firstName,
        string lastName,
        string email,
        Guid departmentId,
        Compensation compensation,
        Address? address = null)
        : base(firstName, lastName, email, departmentId, compensation, address)
    {
        Role = EmployeeRole.Manager;
    }

    public override string GetDisplayLabel() => $"Manager: {FullName}";
}
