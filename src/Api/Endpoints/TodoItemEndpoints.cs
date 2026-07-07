using CleanArchitecture.Application.Features.TodoItems.Commands.Create;
using CleanArchitecture.Application.Features.TodoItems.Queries.GetById;
using CleanArchitecture.Application.Features.TodoItems.Queries.List;
using CleanArchitecture.Api.Infrastructure;
using MediatR;

namespace CleanArchitecture.Api.Endpoints;

public static class TodoItemEndpoints
{
    public static RouteGroupBuilder MapTodoItemEndpoints(this RouteGroupBuilder group)
    {
        var todoItems = group.MapGroup("/todo-items")
            .WithTags("TodoItems")
            .RequireAuthorization();

        todoItems.MapPost("/", CreateTodoItem);
        todoItems.MapGet("/", ListTodoItems);
        todoItems.MapGet("/{id:guid}", GetTodoItemById);

        return group;
    }

    private static async Task<IResult> CreateTodoItem(
        CreateTodoItemRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateTodoItemCommand(request.Title), cancellationToken);

        if (result.IsFailure)
        {
            return result.ToHttpResult();
        }

        return result.ToCreatedResult($"/api/todo-items/{result.Value}");
    }

    private static async Task<IResult> ListTodoItems(ISender sender, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ListTodoItemsQuery(), cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetTodoItemById(Guid id, ISender sender, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetTodoItemByIdQuery(id), cancellationToken);
        return result.ToHttpResult();
    }

    private sealed record CreateTodoItemRequest(string Title);
}
