using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Domain.Repositories;

public interface ITodoItemRepository
{
    Task AddAsync(TodoItem item, CancellationToken cancellationToken = default);
}
