using MediatR;
using OrderManagement.Application.Auth.Common;

namespace OrderManagement.Application.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(string RefreshToken) : IRequest<TokenResponse>;
