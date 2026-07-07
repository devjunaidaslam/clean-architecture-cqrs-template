using CleanArchitecture.Application.Common.Handlers;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Repositories;

namespace CleanArchitecture.Application.Features.TodoItems.Commands.Create;

public sealed class CreateTodoItemCommandHandler : CommandHandlerBase<CreateTodoItemCommand, Guid>
{
    private readonly ITodoItemRepository _repository;

    public CreateTodoItemCommandHandler(ITodoItemRepository repository)
    {
        _repository = repository;
    }

    protected override async Task<Result<Guid>> HandleCommand(
        CreateTodoItemCommand command,
        CancellationToken cancellationToken)
    {
        var item = TodoItem.Create(command.Title);
        await _repository.AddAsync(item, cancellationToken);
        return Result<Guid>.Success(item.Id);
    }
}
