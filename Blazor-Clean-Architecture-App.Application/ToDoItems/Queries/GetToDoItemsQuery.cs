using Blazor_Clean_Architecture_App.Application.ToDoItems.Models;
using MediatR;

namespace Blazor_Clean_Architecture_App.Application.ToDoItems.Queries;

public sealed record GetToDoItemsQuery : IRequest<IReadOnlyList<ToDoItemDto>>;
