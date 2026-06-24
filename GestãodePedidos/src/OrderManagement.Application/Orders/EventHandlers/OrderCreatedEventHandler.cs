using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Common.Events;
using OrderManagement.Domain.Events;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Orders.EventHandlers;

public class OrderCreatedEventHandler : INotificationHandler<DomainEventNotification<OrderCreatedEvent>>
{
    private readonly ILogger<OrderCreatedEventHandler> _logger;

    public OrderCreatedEventHandler(ILogger<OrderCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(DomainEventNotification<OrderCreatedEvent> notification, CancellationToken cancellationToken)
    {
        var @event = notification.Event;
        _logger.LogInformation("OrderCreatedEvent handled: OrderId {OrderId} for CustomerId {CustomerId} with Amount {Amount}", 
            @event.OrderId, @event.CustomerId, @event.TotalAmount);
        return Task.CompletedTask;
    }
}
