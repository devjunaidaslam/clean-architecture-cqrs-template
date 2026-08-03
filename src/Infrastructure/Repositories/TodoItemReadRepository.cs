using System.Linq.Expressions;
using CleanArchitecture.Application.Features.TodoItems;
using CleanArchitecture.Application.Features.TodoItems.Dtos;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Repositories;

public sealed class TodoItemReadRepository : ITodoItemReadRepository
{
    private static readonly Expression<Func<TodoItem, TodoItemDto>> Projection =
        x => new TodoItemDto(x.Id, x.Title, x.IsCompleted, x.CreatedAt);

    private readonly ApplicationDbContext _context;

    public TodoItemReadRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<TodoItemDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.TodoItems
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(Projection)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<TodoItemDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.TodoItems
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Select(Projection)
            .ToListAsync(cancellationToken);
    }
}
