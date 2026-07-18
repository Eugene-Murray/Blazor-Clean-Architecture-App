using AutoMapper;
using Blazor_Clean_Architecture_App.Application.ToDoItems.Models;
using Blazor_Clean_Architecture_App.Domain.Abstractions;
using Blazor_Clean_Architecture_App.Domain.Entities;
using MediatR;

namespace Blazor_Clean_Architecture_App.Application.ToDoItems.Commands;

public sealed class CreateToDoItemCommandHandler(IToDoRepository repository, IMapper mapper) : IRequestHandler<CreateToDoItemCommand, ToDoItemDto>
{
    public async Task<ToDoItemDto> Handle(CreateToDoItemCommand request, CancellationToken cancellationToken)
    {
        var item = mapper.Map<ToDoItem>(request);
        var created = await repository.CreateAsync(item, cancellationToken);

        return mapper.Map<ToDoItemDto>(created);
    }
}
