using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Auth.Commands.Login;
using OrderManagement.Application.Auth.Commands.RefreshToken;
using OrderManagement.Application.Auth.Common;
using System.Threading.Tasks;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<TokenResponse>> Refresh([FromBody] RefreshTokenCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }
}
