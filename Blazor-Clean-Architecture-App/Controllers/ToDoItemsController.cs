using Blazor_Clean_Architecture_App.Application.ToDoItems.Commands;
using Blazor_Clean_Architecture_App.Application.ToDoItems.Models;
using Blazor_Clean_Architecture_App.Application.ToDoItems.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Blazor_Clean_Architecture_App.Controllers;

[ApiController]
[Route("api/todo-items")]
public class ToDoItemsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ToDoItemDto>>> GetToDoItems(CancellationToken cancellationToken)
    {
        var items = await sender.Send(new GetToDoItemsQuery(), cancellationToken);

        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<ToDoItemDto>> CreateToDoItem([FromBody] CreateToDoItemRequest request, CancellationToken cancellationToken)
    {
        var created = await sender.Send(new CreateToDoItemCommand(request.Description), cancellationToken);

        return Created($"/api/todo-items/{created.Id}", created);
    }

    [HttpPut("{id:int}/complete")]
    public async Task<ActionResult<ToDoItemDto>> CompleteToDoItem(int id, CancellationToken cancellationToken)
    {
        var completed = await sender.Send(new CompleteToDoItemCommand(id), cancellationToken);

        if (completed is null)
        {
            return NotFound();
        }

        return Ok(completed);
    }

    public sealed record CreateToDoItemRequest(string Description);
}
