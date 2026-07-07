namespace CleanArchitecture.Application.Features.TodoItems.Dtos;

public sealed record TodoItemDto(
    Guid Id,
    string Title,
    bool IsCompleted,
    DateTimeOffset CreatedAt);
