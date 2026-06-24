using MediatR;
using OrderManagement.Application.Common;
using OrderManagement.Application.Orders.Common;
using System;

namespace OrderManagement.Application.Orders.Queries.ListOrders;

public record ListOrdersQuery(
    string? Cursor,
    int Limit = 20,
    string? Status = null,
    Guid? CustomerId = null
) : IRequest<PagedResult<OrderDto>>;
