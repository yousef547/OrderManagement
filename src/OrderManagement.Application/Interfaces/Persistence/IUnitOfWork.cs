namespace OrderManagement.Application.Interfaces.Persistence;

public interface IUnitOfWork : IAsyncDisposable
{
    ICustomerRepository Customers { get; }

    IOrderRepository Orders { get; }

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task<int> CommitAsync(CancellationToken cancellationToken = default);

    Task RollbackAsync(CancellationToken cancellationToken = default);
}
