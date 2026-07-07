using CleanArchitecture.Application.Common.Models;
using MediatR;

namespace CleanArchitecture.Application.Common.Handlers;

public abstract class QueryHandlerBase<TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IRequest<Result<TResponse>>
{
    protected abstract Task<Result<TResponse>> HandleQuery(TQuery query, CancellationToken cancellationToken);

    public Task<Result<TResponse>> Handle(TQuery query, CancellationToken cancellationToken) =>
        HandleQuery(query, cancellationToken);
}
