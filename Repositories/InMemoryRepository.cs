using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class InMemoryRepository<T> : IRepository<T>
    where T : class, IEntities
{
    private readonly List<T> _items = new List<T>();

    public Task<IEnumerable<T>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<T>>(_items);
    }

    public Task<T?> GetByIdAsync(int id)
    {
        T? item = _items.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(item);
    }

    public Task AddAsync(T entity)
    {
        if (entity.Id == 0)
        {
            int nextId = _items.Count > 0
                ? _items.Max(x => x.Id) + 1
                : 1;

            entity.Id = nextId;
        }

        _items.Add(entity);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(T entity)
    {
        T? existing = _items.FirstOrDefault(x => x.Id == entity.Id);

        if (existing != null)
        {
            _items.Remove(existing);
            _items.Add(entity);
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        T? existing = _items.FirstOrDefault(x => x.Id == id);

        if (existing != null)
        {
            _items.Remove(existing);
        }

        return Task.CompletedTask;
    }
}
