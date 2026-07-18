using Blazor_Clean_Architecture_App.Domain.Abstractions;
using Blazor_Clean_Architecture_App.Domain.Entities;

namespace Blazor_Clean_Architecture_App.Infrastructure.Persistence;

public sealed class InMemoryToDoRepository : IToDoRepository
{
    private static readonly List<ToDoItem> Items = [];
    private static int _nextId = 1;

    public Task<ToDoItem> CreateAsync(ToDoItem item, CancellationToken cancellationToken = default)
    {
        var created = new ToDoItem
        {
            Id = _nextId++,
            Description = item.Description,
            IsDone = item.IsDone
        };

        Items.Add(created);

        return Task.FromResult(created);
    }

    public Task<ToDoItem?> CompleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = Items.SingleOrDefault(existingItem => existingItem.Id == id);

        if (item is null)
        {
            return Task.FromResult<ToDoItem?>(null);
        }

        item.IsDone = true;

        return Task.FromResult<ToDoItem?>(item);
    }

    public Task<IReadOnlyList<ToDoItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<ToDoItem>>(Items.ToList());
    }
}
