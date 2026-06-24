using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Common;
using OrderManagement.Application.Customers.Commands.CreateCustomer;
using OrderManagement.Application.Customers.Commands.UpdateCustomer;
using OrderManagement.Application.Customers.Common;
using OrderManagement.Application.Customers.Queries.GetCustomerById;
using OrderManagement.Application.Customers.Queries.ListCustomers;
using System;
using System.Threading.Tasks;

namespace OrderManagement.API.Controllers;

[Authorize]
[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateCustomerCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> GetById(Guid id)
    {
        var customer = await _mediator.Send(new GetCustomerByIdQuery(id));
        return Ok(customer);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CustomerDto>>> List([FromQuery] string? cursor, [FromQuery] int limit = 20)
    {
        var result = await _mediator.Send(new ListCustomersQuery(cursor, limit));
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest("ID in URL does not match ID in body.");
        }

        await _mediator.Send(command);
        return NoContent();
    }
}
