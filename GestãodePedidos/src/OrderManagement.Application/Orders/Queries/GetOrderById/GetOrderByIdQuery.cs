using MediatR;
using OrderManagement.Application.Orders.Common;
using System;

namespace OrderManagement.Application.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto>;
