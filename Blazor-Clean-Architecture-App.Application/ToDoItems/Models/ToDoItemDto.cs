namespace Blazor_Clean_Architecture_App.Application.ToDoItems.Models;

public sealed record ToDoItemDto(int Id, string Description, bool IsDone);
