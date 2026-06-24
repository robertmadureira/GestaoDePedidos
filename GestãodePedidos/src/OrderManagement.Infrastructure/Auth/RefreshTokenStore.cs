using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Infrastructure.Auth;

public class RefreshTokenStore
{
    private readonly AppDbContext _context;

    public RefreshTokenStore(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByRefreshTokenAsync(string token, CancellationToken ct)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.RefreshToken == token, ct);
    }

    public async Task UpdateAsync(User user, CancellationToken ct)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync(ct);
    }
}
