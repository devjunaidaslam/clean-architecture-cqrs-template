using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Events;
using FluentAssertions;

namespace CleanArchitecture.Domain.UnitTests;

public class TodoItemTests
{
    [Fact]
    public void Create_sets_title_and_defaults()
    {
        var item = TodoItem.Create("  Ship release  ");

        item.Title.Should().Be("Ship release");
        item.IsCompleted.Should().BeFalse();
        item.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_raises_domain_event()
    {
        var item = TodoItem.Create("Write tests");

        item.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<TodoItemCreatedEvent>()
            .Which.Title.Should().Be("Write tests");
    }

    [Fact]
    public void Complete_marks_item_completed()
    {
        var item = TodoItem.Create("Close ticket");

        item.Complete();

        item.IsCompleted.Should().BeTrue();
    }
}
