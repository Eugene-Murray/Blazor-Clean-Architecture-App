using Blazor_Clean_Architecture_App.Domain.Entities;

namespace Blazor_Clean_Architecture_App.Domain.Abstractions;

public interface IToDoRepository
{
    Task<IReadOnlyList<ToDoItem>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ToDoItem> CreateAsync(ToDoItem item, CancellationToken cancellationToken = default);

    Task<ToDoItem?> CompleteAsync(int id, CancellationToken cancellationToken = default);
}
