using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.Infrastructure.Repositories;

/// <summary>A small in-memory CRUD repository backed by a dictionary.</summary>
public class InMemoryRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly Dictionary<Guid, T> Storage = new();

    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Storage.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<T> items = Storage.Values.ToList();
        return Task.FromResult(items);
    }

    public Task<T> AddAsync(T item, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(item);
        if (!Storage.TryAdd(item.Id, item)) throw new InvalidOperationException("An item with this ID already exists.");
        return Task.FromResult(item);
    }

    public Task UpdateAsync(T item, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(item);
        if (!Storage.ContainsKey(item.Id)) throw new KeyNotFoundException($"No {typeof(T).Name} with ID {item.Id} exists.");
        Storage[item.Id] = item;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!Storage.Remove(id)) throw new KeyNotFoundException($"No {typeof(T).Name} with ID {id} exists.");
        return Task.CompletedTask;
    }
}
