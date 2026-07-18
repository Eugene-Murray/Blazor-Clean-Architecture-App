using AutoMapper;
using Blazor_Clean_Architecture_App.Application.ToDoItems.Models;
using Blazor_Clean_Architecture_App.Domain.Abstractions;
using MediatR;

namespace Blazor_Clean_Architecture_App.Application.ToDoItems.Commands;

public sealed class CompleteToDoItemCommandHandler(IToDoRepository repository, IMapper mapper) : IRequestHandler<CompleteToDoItemCommand, ToDoItemDto?>
{
    public async Task<ToDoItemDto?> Handle(CompleteToDoItemCommand request, CancellationToken cancellationToken)
    {
        var completed = await repository.CompleteAsync(request.Id, cancellationToken);

        return completed is null ? null : mapper.Map<ToDoItemDto>(completed);
    }
}
