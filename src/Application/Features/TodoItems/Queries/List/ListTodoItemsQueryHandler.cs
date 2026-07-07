using CleanArchitecture.Application.Common.Handlers;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Features.TodoItems.Dtos;

namespace CleanArchitecture.Application.Features.TodoItems.Queries.List;

public sealed class ListTodoItemsQueryHandler : QueryHandlerBase<ListTodoItemsQuery, IReadOnlyList<TodoItemDto>>
{
    private readonly ITodoItemReadRepository _readRepository;

    public ListTodoItemsQueryHandler(ITodoItemReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    protected override async Task<Result<IReadOnlyList<TodoItemDto>>> HandleQuery(
        ListTodoItemsQuery query,
        CancellationToken cancellationToken)
    {
        var items = await _readRepository.ListAsync(cancellationToken);
        return Result<IReadOnlyList<TodoItemDto>>.Success(items);
    }
}
