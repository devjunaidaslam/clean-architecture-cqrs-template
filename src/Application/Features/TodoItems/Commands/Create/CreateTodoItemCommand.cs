using CleanArchitecture.Application.Common.Models;
using MediatR;

namespace CleanArchitecture.Application.Features.TodoItems.Commands.Create;

public sealed record CreateTodoItemCommand(string Title) : IRequest<Result<Guid>>;
