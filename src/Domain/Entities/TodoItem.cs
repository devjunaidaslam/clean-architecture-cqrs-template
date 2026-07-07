using CleanArchitecture.Domain.Common.Entities;
using CleanArchitecture.Domain.Events;

namespace CleanArchitecture.Domain.Entities;

public class TodoItem : AuditableEntity
{
    public string Title { get; private set; } = string.Empty;

    public bool IsCompleted { get; private set; }

    private TodoItem()
    {
    }

    public static TodoItem Create(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        var item = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            IsCompleted = false
        };

        item.AddDomainEvent(new TodoItemCreatedEvent(item.Id, item.Title));
        return item;
    }

    public void Complete() => IsCompleted = true;
}
