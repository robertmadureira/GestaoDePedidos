using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Audit.Common;
using OrderManagement.Application.Audit.Queries.GetAuditLogs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrderManagement.API.Controllers;

[Authorize]
[ApiController]
[Route("api/audit")]
public class AuditController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuditController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{entityId}")]
    public async Task<ActionResult<IAsyncEnumerable<AuditLogDto>>> GetByEntityId(Guid entityId, CancellationToken ct = default)
    {
        var logs = await _mediator.Send(new GetAuditLogsQuery(entityId), ct);
        return Ok(logs);
    }
}
