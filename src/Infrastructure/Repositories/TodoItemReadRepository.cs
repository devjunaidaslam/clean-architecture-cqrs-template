using CleanArchitecture.Application.Features.TodoItems;
using CleanArchitecture.Application.Features.TodoItems.Dtos;
using CleanArchitecture.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Repositories;

public sealed class TodoItemReadRepository : ITodoItemReadRepository
{
    private readonly ApplicationDbContext _context;

    public TodoItemReadRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<TodoItemDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.TodoItems
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new TodoItemDto(x.Id, x.Title, x.IsCompleted, x.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<TodoItemDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var items = await _context.TodoItems
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new TodoItemDto(x.Id, x.Title, x.IsCompleted, x.CreatedAt))
            .ToListAsync(cancellationToken);

        return items;
    }
}
