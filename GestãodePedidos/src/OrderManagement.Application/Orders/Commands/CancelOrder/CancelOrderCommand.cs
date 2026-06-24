using MediatR;
using System;

namespace OrderManagement.Application.Orders.Commands.CancelOrder;

public record CancelOrderCommand(
    Guid Id,
    string Reason
) : IRequest;
