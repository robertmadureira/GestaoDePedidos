using MediatR;
using OrderManagement.Application.Audit.Common;
using System;
using System.Collections.Generic;

namespace OrderManagement.Application.Audit.Queries.GetAuditLogs;

public record GetAuditLogsQuery(Guid EntityId) : IRequest<IAsyncEnumerable<AuditLogDto>>;
