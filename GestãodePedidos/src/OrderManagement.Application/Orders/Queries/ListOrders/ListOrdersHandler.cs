using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Common;
using OrderManagement.Application.Orders.Common;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Repositories;
using OrderManagement.Domain.ValueObjects;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Orders.Queries.ListOrders;

public class ListOrdersHandler : IRequestHandler<ListOrdersQuery, PagedResult<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;

    public ListOrdersHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<PagedResult<OrderDto>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = _orderRepository.GetQueryable();

        // Apply filters
        if (request.CustomerId.HasValue)
        {
            query = query.Where(o => o.CustomerId == request.CustomerId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<OrderStatus>(request.Status, true, out var statusEnum))
        {
            query = query.Where(o => o.Status == statusEnum);
        }

        // Apply cursor-based pagination
        var cursorData = CursorSerializer.Deserialize(request.Cursor);
        if (cursorData != null)
        {
            var cursorDate = cursorData.Value.CreatedAt;
            var cursorId = cursorData.Value.Id;
            query = query.Where(o => o.CreatedAt < cursorDate || (o.CreatedAt == cursorDate && o.Id < cursorId));
        }

        query = query
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id)
            .Take(request.Limit + 1);

        var orders = await query.ToListAsync(cancellationToken);

        var hasNextPage = orders.Count > request.Limit;
        if (hasNextPage)
        {
            orders.RemoveAt(orders.Count - 1);
        }

        var dtos = orders.Select(o => new OrderDto(
            o.Id,
            o.CustomerId,
            o.Status.ToString(),
            o.TotalAmount.Amount,
            o.TotalAmount.Currency,
            o.CreatedAt,
            o.UpdatedAt,
            o.Items.Select(i => new OrderItemDto(
                i.Id,
                i.ProductId,
                i.ProductName,
                i.Quantity,
                i.UnitPrice.Amount,
                i.TotalPrice.Amount
            )).ToList()
        )).ToList();

        string? nextCursor = null;
        if (hasNextPage && orders.Count > 0)
        {
            var lastOrder = orders[^1];
            nextCursor = CursorSerializer.Serialize(lastOrder.CreatedAt, lastOrder.Id);
        }

        return new PagedResult<OrderDto>(dtos, nextCursor, hasNextPage);
    }
}
