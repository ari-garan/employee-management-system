using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Domain.Entities;

/// <summary>A department has a name and a simple code used by the sample application.</summary>
public class Department : BaseEntity
{
    public string Name { get; private set; }
    public DepartmentCode Code { get; private set; }

    public Department(string name, DepartmentCode code)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Department name is required.", nameof(name));
        Name = name.Trim();
        Code = code;
    }
}
