using System.Collections.Concurrent;
using FitnessCenter.Core.Domain;

namespace FitnessCenter.Core.Repositories;

public sealed class InMemoryRepository<T> : IRepository<T> where T : EntityBase
{
    private readonly ConcurrentDictionary<Guid, T> _store = new();

    public IReadOnlyList<T> GetAll() => _store.Values.ToList().AsReadOnly();

    public T? GetById(Guid id) => _store.TryGetValue(id, out var entity) ? entity : null;

    public void Add(T entity)
    {
        if (!_store.TryAdd(entity.Id, entity))
            throw new InvalidOperationException($"Entity with ID {entity.Id} already exists.");
    }

    public void Update(T entity)
    {
        if (!_store.ContainsKey(entity.Id))
            throw new KeyNotFoundException($"Entity with ID {entity.Id} was not found.");
        _store[entity.Id] = entity;
    }

    public bool Delete(Guid id) => _store.TryRemove(id, out _);
}
