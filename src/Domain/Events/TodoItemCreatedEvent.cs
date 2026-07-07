using CleanArchitecture.Domain.Common.Events;

namespace CleanArchitecture.Domain.Events;

public sealed class TodoItemCreatedEvent : DomainEvent
{
    public Guid TodoItemId { get; }

    public string Title { get; }

    public TodoItemCreatedEvent(Guid todoItemId, string title)
    {
        TodoItemId = todoItemId;
        Title = title;
    }
}
