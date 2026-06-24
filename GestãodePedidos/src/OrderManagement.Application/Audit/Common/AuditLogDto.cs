using System;

namespace OrderManagement.Application.Audit.Common;

public record AuditLogDto(
    Guid Id,
    string Entity,
    Guid EntityId,
    string Action,
    string? ChangedBy,
    DateTime ChangedAt,
    string? Snapshot
);
