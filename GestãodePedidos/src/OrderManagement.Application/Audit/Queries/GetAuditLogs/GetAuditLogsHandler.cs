using MediatR;
using OrderManagement.Application.Audit.Common;
using OrderManagement.Application.Common.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Audit.Queries.GetAuditLogs;

public class GetAuditLogsHandler : IRequestHandler<GetAuditLogsQuery, IAsyncEnumerable<AuditLogDto>>
{
    private readonly IAuditRepository _auditRepository;

    public GetAuditLogsHandler(IAuditRepository auditRepository)
    {
        _auditRepository = auditRepository;
    }

    public Task<IAsyncEnumerable<AuditLogDto>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var logs = _auditRepository.GetAuditLogsAsync(request.EntityId);
        return Task.FromResult(logs);
    }
}
