using CleanArchitecture.Application.Features.TodoItems.Commands.Create;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace CleanArchitecture.Application.UnitTests;

public class CreateTodoItemCommandHandlerTests
{
    [Fact]
    public async Task Handle_persists_item_and_returns_id()
    {
        var repository = new Mock<ITodoItemRepository>();
        TodoItem? captured = null;

        repository
            .Setup(r => r.AddAsync(It.IsAny<TodoItem>(), It.IsAny<CancellationToken>()))
            .Callback<TodoItem, CancellationToken>((item, _) => captured = item)
            .Returns(Task.CompletedTask);

        var handler = new CreateTodoItemCommandHandler(repository.Object);

        var result = await handler.Handle(new CreateTodoItemCommand("Plan sprint"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        captured.Should().NotBeNull();
        captured!.Title.Should().Be("Plan sprint");
        repository.Verify(r => r.AddAsync(It.IsAny<TodoItem>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
