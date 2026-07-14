using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Interfaces.Persistence;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<Order?> GetOrderDetailsAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetCustomerOrdersAsync(Guid customerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetPendingOrdersAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetCompletedOrdersAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetPagedOrdersAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
