using MediatR;
using System;

namespace OrderManagement.Application.Orders.Commands.PayOrder;

public record PayOrderCommand(
    Guid Id,
    string IdempotencyKey
) : IRequest;
