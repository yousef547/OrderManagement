using Microsoft.EntityFrameworkCore.Storage;
using OrderManagement.Application.Interfaces.Persistence;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.Infrastructure.UnitOfWork;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(ApplicationDbContext dbContext, ICustomerRepository customers, IOrderRepository orders)
    {
        _dbContext = dbContext;
        Customers = customers;
        Orders = orders;
    }

    public ICustomerRepository Customers { get; }

    public IOrderRepository Orders { get; }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
        {
            return;
        }

        _transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var affectedRows = await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            if (_transaction is not null)
            {
                await _transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                await _transaction.DisposeAsync().ConfigureAwait(false);
                _transaction = null;
            }

            return affectedRows;
        }
        catch
        {
            await RollbackAsync(cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
        await _transaction.DisposeAsync().ConfigureAwait(false);
        _transaction = null;
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync().ConfigureAwait(false);
        }

        await _dbContext.DisposeAsync().ConfigureAwait(false);
    }
}
