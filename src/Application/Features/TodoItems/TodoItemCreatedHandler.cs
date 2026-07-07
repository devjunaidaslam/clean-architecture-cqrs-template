using CleanArchitecture.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CleanArchitecture.Application.Features.TodoItems;

public sealed class TodoItemCreatedHandler : INotificationHandler<TodoItemCreatedEvent>
{
    private readonly ILogger<TodoItemCreatedHandler> _logger;

    public TodoItemCreatedHandler(ILogger<TodoItemCreatedHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(TodoItemCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "TodoItemCreated {TodoItemId} {Title}",
            notification.TodoItemId,
            notification.Title);

        return Task.CompletedTask;
    }
}
