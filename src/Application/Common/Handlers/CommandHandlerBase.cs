using CleanArchitecture.Application.Common.Models;
using MediatR;

namespace CleanArchitecture.Application.Common.Handlers;

public abstract class CommandHandlerBase<TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : IRequest<Result<TResponse>>
{
    protected abstract Task<Result<TResponse>> HandleCommand(TCommand command, CancellationToken cancellationToken);

    public Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken) =>
        HandleCommand(command, cancellationToken);
}
