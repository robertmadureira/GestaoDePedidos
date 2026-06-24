using OrderManagement.Application.Audit.Common;
using System;
using System.Collections.Generic;

namespace OrderManagement.Application.Common.Interfaces;

public interface IAuditRepository
{
    IAsyncEnumerable<AuditLogDto> GetAuditLogsAsync(Guid entityId);
}
