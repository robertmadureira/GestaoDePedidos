using System;

namespace OrderManagement.Application.Products.Common;

public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    int StockQuantity,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
