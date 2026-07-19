namespace WhyHub.Application.Common.Interfaces;

/// <summary>
/// Coordinates atomic persistence operations across the application layer.
/// </summary>
public interface IUnitOfWork
{
    Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> action,
        CancellationToken cancellationToken = default);
}
