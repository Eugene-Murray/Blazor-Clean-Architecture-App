using AutoMapper;
using Blazor_Clean_Architecture_App.Application.ToDoItems.Commands;
using Blazor_Clean_Architecture_App.Application.ToDoItems.Models;
using Blazor_Clean_Architecture_App.Domain.Entities;

namespace Blazor_Clean_Architecture_App.Application.ToDoItems.Mapping;

public sealed class ToDoItemMappingProfile : Profile
{
    public ToDoItemMappingProfile()
    {
        CreateMap<CreateToDoItemCommand, ToDoItem>();
        CreateMap<ToDoItem, ToDoItemDto>();
    }
}
