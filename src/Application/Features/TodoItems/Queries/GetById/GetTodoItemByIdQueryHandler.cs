using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Features.TodoItems.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Features.TodoItems.Queries.GetById;

public sealed class GetTodoItemByIdQueryHandler : IRequestHandler<GetTodoItemByIdQuery, Result<TodoItemDto>>
{
    private readonly ITodoItemReadRepository _readRepository;

    public GetTodoItemByIdQueryHandler(ITodoItemReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<Result<TodoItemDto>> Handle(GetTodoItemByIdQuery query, CancellationToken cancellationToken)
    {
        var item = await _readRepository.GetByIdAsync(query.Id, cancellationToken);

        if (item is null)
        {
            return Result<TodoItemDto>.Failure(Errors.NotFound("TodoItem", query.Id));
        }

        return Result<TodoItemDto>.Success(item);
    }
}
