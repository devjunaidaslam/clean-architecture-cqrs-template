using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Features.TodoItems.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Features.TodoItems.Queries.GetById;

public sealed record GetTodoItemByIdQuery(Guid Id) : IRequest<Result<TodoItemDto>>;
