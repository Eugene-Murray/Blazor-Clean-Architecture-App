namespace Blazor_Clean_Architecture_App.Domain.Entities;

public class ToDoItem
{
    public int Id { get; set; }

    public required string Description { get; set; }

    public bool IsDone { get; set; }
}
