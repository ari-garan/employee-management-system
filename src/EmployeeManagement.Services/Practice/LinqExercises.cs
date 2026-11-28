using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Services.Practice;

/// <summary>Eight small LINQ exercises over the in-memory employee collection.</summary>
public static class LinqExercises
{
    /// <summary>Filters by department. Time O(n); output space O(k).</summary>
    public static List<Employee> FilterByDepartment(IEnumerable<Employee> employees, Guid departmentId)
    {
        ArgumentNullException.ThrowIfNull(employees);
        return employees.Where(employee => employee.DepartmentId == departmentId).ToList();
    }

    /// <summary>Projects employees to display labels. Time O(n); output space O(n).</summary>
    public static List<string> ProjectDisplayLabels(IEnumerable<Employee> employees)
    {
        ArgumentNullException.ThrowIfNull(employees);
        return employees.Select(employee => employee.GetDisplayLabel()).ToList();
    }

    /// <summary>Sorts by surname and first name. Time O(n log n); output space O(n).</summary>
    public static List<Employee> SortByName(IEnumerable<Employee> employees)
    {
        ArgumentNullException.ThrowIfNull(employees);
        return employees.OrderBy(employee => employee.LastName).ThenBy(employee => employee.FirstName).ToList();
    }

    /// <summary>Groups employees by department and counts each group. Time O(n); output space O(u).</summary>
    public static Dictionary<Guid, int> CountByDepartment(IEnumerable<Employee> employees)
    {
        ArgumentNullException.ThrowIfNull(employees);
        return employees.GroupBy(employee => employee.DepartmentId)
            .ToDictionary(group => group.Key, group => group.Count());
    }

    /// <summary>Searches names without case sensitivity. Time O(n); output space O(k).</summary>
    public static List<Employee> SearchByName(IEnumerable<Employee> employees, string searchText)
    {
        ArgumentNullException.ThrowIfNull(employees);
        ArgumentException.ThrowIfNullOrWhiteSpace(searchText);
        return employees
            .Where(employee => employee.FullName.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    /// <summary>Selects distinct department IDs and sorts them. Time O(n log u); output space O(u).</summary>
    public static List<Guid> GetDistinctDepartmentIds(IEnumerable<Employee> employees)
    {
        ArgumentNullException.ThrowIfNull(employees);
        return employees.Select(employee => employee.DepartmentId).Distinct().OrderBy(id => id).ToList();
    }

    /// <summary>Checks whether any employee belongs to a department. Time O(n) worst case; extra space O(1).</summary>
    public static bool HasEmployeesInDepartment(IEnumerable<Employee> employees, Guid departmentId)
    {
        ArgumentNullException.ThrowIfNull(employees);
        return employees.Any(employee => employee.DepartmentId == departmentId);
    }

    /// <summary>Checks all addresses against an email domain. Time O(n) worst case; extra space O(1).</summary>
    public static bool AllHaveEmailDomain(IEnumerable<Employee> employees, string requiredDomain)
    {
        ArgumentNullException.ThrowIfNull(employees);
        ArgumentException.ThrowIfNullOrWhiteSpace(requiredDomain);
        var domain = requiredDomain.Trim().TrimStart('@');
        return employees.All(employee => employee.Email.EndsWith($"@{domain}", StringComparison.OrdinalIgnoreCase));
    }
}
