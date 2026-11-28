using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories;

public sealed class EfDepartmentRepository(EmployeeManagementDbContext db) : IDepartmentRepository
{
    public Task<Department?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Departments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Department>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Departments.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public async Task<Department> AddAsync(Department item, CancellationToken cancellationToken = default)
    {
        db.Departments.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task UpdateAsync(Department item, CancellationToken cancellationToken = default)
    {
        db.Departments.Update(item);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var department = await db.Departments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (department is null) return;
        db.Departments.Remove(department);
        await db.SaveChangesAsync(cancellationToken);
    }
}
