using MediatR;
using System;

namespace OrderManagement.Application.Products.Commands.UpdateStock;

public record UpdateStockCommand(
    Guid Id,
    int NewQuantity
) : IRequest;
