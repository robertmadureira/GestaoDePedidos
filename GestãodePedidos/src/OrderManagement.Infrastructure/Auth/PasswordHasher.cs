using Microsoft.AspNetCore.Identity;
using OrderManagement.Application.Common.Interfaces;

namespace OrderManagement.Infrastructure.Auth;

public class PasswordHasher : IPasswordHasher
{
    // Using a dummy object since PasswordHasher<TUser> requires a reference type parameter
    private readonly PasswordHasher<object> _hasher = new();

    public string HashPassword(string password)
    {
        return _hasher.HashPassword(new object(), password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        var result = _hasher.VerifyHashedPassword(new object(), passwordHash, password);
        return result == PasswordVerificationResult.Success;
    }
}
