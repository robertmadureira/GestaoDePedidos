using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Audit.Common;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OrderManagement.Infrastructure.Persistence.Repositories;

public class AuditRepository : IAuditRepository
{
    private readonly AppDbContext _context;

    public AuditRepository(AppDbContext context)
    {
        _context = context;
    }

    public async IAsyncEnumerable<AuditLogDto> GetAuditLogsAsync(Guid entityId)
    {
        // Using AsAsyncEnumerable and yield return to stream rows asynchronously from database without loading all into memory
        var logsQuery = _context.AuditLogs
            .AsNoTracking()
            .Where(x => x.EntityId == entityId)
            .OrderByDescending(x => x.ChangedAt)
            .AsAsyncEnumerable();

        await foreach (var log in logsQuery)
        {
            yield return new AuditLogDto(
                log.Id,
                log.Entity,
                log.EntityId,
                log.Action,
                log.ChangedBy,
                log.ChangedAt,
                log.Snapshot
            );
        }
    }
}
