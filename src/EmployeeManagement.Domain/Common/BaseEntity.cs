namespace EmployeeManagement.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; } = Guid.NewGuid();
}
