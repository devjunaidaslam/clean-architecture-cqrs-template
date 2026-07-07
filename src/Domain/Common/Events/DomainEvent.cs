using MediatR;

namespace CleanArchitecture.Domain.Common.Events;

public abstract class DomainEvent : INotification
{
    public DateTimeOffset OccurredOn { get; } = DateTimeOffset.UtcNow;
}
