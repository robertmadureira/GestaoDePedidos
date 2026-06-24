using OrderManagement.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<User?> GetByRefreshTokenAsync(string token, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
    void Update(User user);
}
