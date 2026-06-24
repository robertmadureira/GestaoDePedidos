using MediatR;
using System;
using System.Collections.Generic;

namespace OrderManagement.Application.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    Guid CustomerId,
    string Currency,
    List<CreateOrderItemCommand> Items
) : IRequest<Guid>;

public record CreateOrderItemCommand(
    Guid ProductId,
    int Quantity
);
