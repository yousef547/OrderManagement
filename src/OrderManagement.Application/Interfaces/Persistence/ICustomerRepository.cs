using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Interfaces.Persistence;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<Customer?> GetWithOrdersAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
}
