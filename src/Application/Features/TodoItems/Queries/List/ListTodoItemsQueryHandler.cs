using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Features.TodoItems.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Features.TodoItems.Queries.List;

public sealed class ListTodoItemsQueryHandler : IRequestHandler<ListTodoItemsQuery, Result<IReadOnlyList<TodoItemDto>>>
{
    private readonly ITodoItemReadRepository _readRepository;

    public ListTodoItemsQueryHandler(ITodoItemReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<Result<IReadOnlyList<TodoItemDto>>> Handle(
        ListTodoItemsQuery query,
        CancellationToken cancellationToken)
    {
        var items = await _readRepository.ListAsync(cancellationToken);
        return Result<IReadOnlyList<TodoItemDto>>.Success(items);
    }
}
