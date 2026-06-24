using MediatR;
using OrderManagement.Application.Auth.Common;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Auth.Commands.RefreshToken;

public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, TokenResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;

    public RefreshTokenHandler(
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task<TokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByRefreshTokenAsync(request.RefreshToken, cancellationToken);
        if (user == null || user.RefreshTokenExpiresAt < DateTime.UtcNow)
        {
            throw new UnauthorizedException("Invalid or expired refresh token.");
        }

        // Token rotation: invalidates the old one and generates a new one
        var newRefreshToken = Guid.NewGuid().ToString();
        var newExpiry = DateTime.UtcNow.AddDays(7);
        user.UpdateRefreshToken(newRefreshToken, newExpiry);

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var newAccessToken = _jwtTokenGenerator.GenerateToken(user);

        return new TokenResponse(newAccessToken, newRefreshToken);
    }
}
