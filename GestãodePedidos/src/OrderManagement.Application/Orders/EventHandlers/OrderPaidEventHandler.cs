using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Common.Events;
using OrderManagement.Domain.Events;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Orders.EventHandlers;

public class OrderPaidEventHandler : INotificationHandler<DomainEventNotification<OrderPaidEvent>>
{
    private readonly ILogger<OrderPaidEventHandler> _logger;

    public OrderPaidEventHandler(ILogger<OrderPaidEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(DomainEventNotification<OrderPaidEvent> notification, CancellationToken cancellationToken)
    {
        var @event = notification.Event;
        _logger.LogInformation("OrderPaidEvent handled: OrderId {OrderId} is now fully paid.", @event.OrderId);
        return Task.CompletedTask;
    }
}
