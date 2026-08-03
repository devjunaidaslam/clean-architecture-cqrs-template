using CleanArchitecture.Domain;
using FluentValidation;

namespace CleanArchitecture.Application.Features.TodoItems.Commands.Create;

public sealed class CreateTodoItemCommandValidator : AbstractValidator<CreateTodoItemCommand>
{
    public CreateTodoItemCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(TodoItemConstraints.TitleMaxLength);
    }
}
