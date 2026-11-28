using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories;

public sealed class EfEmployeeRepository(EmployeeManagementDbContext db) : IEmployeeRepository
{
    public Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Employees.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Employees.AsNoTracking().OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync(cancellationToken);

    public async Task<Employee> AddAsync(Employee item, CancellationToken cancellationToken = default)
    {
        db.Employees.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task UpdateAsync(Employee item, CancellationToken cancellationToken = default)
    {
        db.Employees.Update(item);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await db.Employees.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (employee is null) return;
        db.Employees.Remove(employee);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Employee>> GetByDepartmentIdAsync(Guid departmentId, CancellationToken cancellationToken = default) =>
        await db.Employees.AsNoTracking().Where(x => x.DepartmentId == departmentId)
            .OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync(cancellationToken);

    public Task<Employee?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        db.Employees.FirstOrDefaultAsync(x => x.Email.ToLower() == email.ToLower(), cancellationToken);

    public async Task<(IReadOnlyList<Employee> Items, int TotalCount)> GetPageAsync(
        string? searchText, Guid? departmentId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        IQueryable<Employee> query = db.Employees.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = $"%{searchText.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.FirstName + " " + x.LastName, term));
        }
        if (departmentId is not null) query = query.Where(x => x.DepartmentId == departmentId.Value);

        var count = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(x => x.LastName).ThenBy(x => x.FirstName)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, count);
    }
}
