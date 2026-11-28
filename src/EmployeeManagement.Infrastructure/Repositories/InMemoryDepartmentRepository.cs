using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.Infrastructure.Repositories;

public sealed class InMemoryDepartmentRepository : InMemoryRepository<Department>, IDepartmentRepository
{
}
