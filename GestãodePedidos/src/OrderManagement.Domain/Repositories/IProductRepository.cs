using System.Linq;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Product product, CancellationToken ct);
    void Update(Product product);
    IQueryable<Product> GetQueryable();
}
