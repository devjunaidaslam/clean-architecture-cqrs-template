using CleanArchitecture.Application.Features.TodoItems.Dtos;

namespace CleanArchitecture.Application.Features.TodoItems;

public interface ITodoItemReadRepository
{
    Task<TodoItemDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TodoItemDto>> ListAsync(CancellationToken cancellationToken = default);
}
