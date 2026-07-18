using AutoMapper;
using Blazor_Clean_Architecture_App.Application.ToDoItems.Models;
using Blazor_Clean_Architecture_App.Domain.Abstractions;
using MediatR;

namespace Blazor_Clean_Architecture_App.Application.ToDoItems.Queries;

public sealed class GetToDoItemsQueryHandler(IToDoRepository repository, IMapper mapper) : IRequestHandler<GetToDoItemsQuery, IReadOnlyList<ToDoItemDto>>
{
    public async Task<IReadOnlyList<ToDoItemDto>> Handle(GetToDoItemsQuery request, CancellationToken cancellationToken)
    {
        var items = await repository.GetAllAsync(cancellationToken);

        return mapper.Map<IReadOnlyList<ToDoItemDto>>(items);
    }
}
