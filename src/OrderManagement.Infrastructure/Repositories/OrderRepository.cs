using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Interfaces.Persistence;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.Infrastructure.Repositories;

public sealed class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<Order?> GetOrderDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await IncludeOrderDetails(DbContext.Orders.AsNoTracking())
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<Order>> GetCustomerOrdersAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await IncludeOrderDetails(DbContext.Orders.AsNoTracking())
            .Where(order => order.CustomerId == customerId)
            .OrderByDescending(order => order.OrderDate)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<Order>> GetPendingOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await IncludeOrderDetails(DbContext.Orders.AsNoTracking())
            .Where(order => order.Status == OrderStatus.Pending)
            .OrderBy(order => order.OrderDate)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<Order>> GetCompletedOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await IncludeOrderDetails(DbContext.Orders.AsNoTracking())
            .Where(order => order.Status == OrderStatus.Completed)
            .OrderByDescending(order => order.OrderDate)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<Order>> GetPagedOrdersAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 200);

        return await IncludeOrderDetails(DbContext.Orders.AsNoTracking())
            .OrderByDescending(order => order.OrderDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    private static IQueryable<Order> IncludeOrderDetails(IQueryable<Order> query)
    {
        return query
            .AsSplitQuery()
            .Include(order => order.Customer)
            .Include(order => order.Items);
    }
}
