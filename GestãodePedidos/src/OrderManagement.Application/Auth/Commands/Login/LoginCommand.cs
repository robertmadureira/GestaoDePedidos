using MediatR;
using OrderManagement.Application.Auth.Common;

namespace OrderManagement.Application.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<TokenResponse>;
