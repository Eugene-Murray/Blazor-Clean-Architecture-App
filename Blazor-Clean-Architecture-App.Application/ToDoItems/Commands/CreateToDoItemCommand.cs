using Blazor_Clean_Architecture_App.Application.ToDoItems.Models;
using MediatR;

namespace Blazor_Clean_Architecture_App.Application.ToDoItems.Commands;

public sealed record CreateToDoItemCommand(string Description) : IRequest<ToDoItemDto>;
