using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Common;
using OrderManagement.Application.Products.Commands.CreateProduct;
using OrderManagement.Application.Products.Commands.UpdateStock;
using OrderManagement.Application.Products.Common;
using OrderManagement.Application.Products.Queries.GetProductById;
using OrderManagement.Application.Products.Queries.ListProducts;
using System;
using System.Threading.Tasks;

namespace OrderManagement.API.Controllers;

[Authorize]
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize(Roles = "admin")]
    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateProductCommand command, CancellationToken ct)
    {
        var id = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetById(Guid id, CancellationToken ct)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id), ct);
        return Ok(product);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> List([FromQuery] string? cursor, [FromQuery] int limit = 20, CancellationToken ct = default)
    {
        var result = await _mediator.Send(new ListProductsQuery(cursor, limit), ct);
        return Ok(result);
    }

    [Authorize(Roles = "admin")]
    [HttpPut("{id}/stock")]
    public async Task<IActionResult> UpdateStock(Guid id, [FromBody] UpdateStockCommand command, CancellationToken ct)
    {
        if (id != command.Id)
        {
            return BadRequest("ID in URL does not match ID in body.");
        }

        await _mediator.Send(command, ct);
        return NoContent();
    }
}
