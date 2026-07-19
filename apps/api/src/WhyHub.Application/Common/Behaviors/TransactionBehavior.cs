namespace WhyHub.Application.Common.Behaviors;

using MediatR;
using WhyHub.Application.Common.Interfaces;

/// <summary>
/// Wraps transactional MediatR requests in a database transaction.
/// </summary>
public sealed class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, ITransactionalRequest
{
    private readonly IUnitOfWork _unitOfWork;

    public TransactionBehavior(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken) =>
        _unitOfWork.ExecuteInTransactionAsync(_ => next(cancellationToken), cancellationToken);
}
