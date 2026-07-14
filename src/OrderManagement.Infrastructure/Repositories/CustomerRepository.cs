using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Interfaces.Persistence;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.Infrastructure.Repositories;

public sealed class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<Customer?> GetWithOrdersAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbContext.Customers
            .AsNoTracking()
            .AsSplitQuery()
            .Include(customer => customer.Orders)
            .FirstOrDefaultAsync(customer => customer.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await DbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(customer => customer.Email == email, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await DbContext.Customers
            .AsNoTracking()
            .AnyAsync(customer => customer.Email == email, cancellationToken)
            .ConfigureAwait(false);
    }
}
