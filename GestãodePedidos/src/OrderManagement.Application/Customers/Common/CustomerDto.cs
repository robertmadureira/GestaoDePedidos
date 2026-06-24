using System;

namespace OrderManagement.Application.Customers.Common;

public record CustomerDto(
    Guid Id,
    string Name,
    string Email,
    string? Street,
    string? City,
    string? ZipCode,
    DateTime CreatedAt
);
