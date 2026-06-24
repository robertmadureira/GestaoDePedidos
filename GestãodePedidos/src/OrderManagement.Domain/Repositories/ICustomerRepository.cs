using System.Linq;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Customer customer, CancellationToken ct);
    void Update(Customer customer);
    IQueryable<Customer> GetQueryable();
}
