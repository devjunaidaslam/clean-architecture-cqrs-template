using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Features.TodoItems.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Features.TodoItems.Queries.List;

public sealed record ListTodoItemsQuery : IRequest<Result<IReadOnlyList<TodoItemDto>>>;
