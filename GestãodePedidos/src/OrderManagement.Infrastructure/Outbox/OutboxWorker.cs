using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MediatR;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Repositories;
using OrderManagement.Application.Common.Events;
using OrderManagement.Domain.Events;
using OrderManagement.Application.Common.Interfaces;
using System;
using System.Buffers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Infrastructure.Outbox;

public class OutboxWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OutboxWorker> _logger;

    public OutboxWorker(IServiceProvider serviceProvider, ILogger<OutboxWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OutboxWorker background service is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOutboxMessagesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred executing OutboxWorker.");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }

        _logger.LogInformation("OutboxWorker background service is stopping.");
    }

    private async Task ProcessOutboxMessagesAsync(CancellationToken ct)
    {
        using var scope = _serviceProvider.CreateScope();
        var outboxRepository = scope.ServiceProvider.GetRequiredService<IOutboxRepository>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        const int batchSize = 20;
        var pendingMessages = await outboxRepository.GetPendingAsync(batchSize, ct);

        if (pendingMessages.Count == 0)
        {
            return;
        }

        _logger.LogInformation("Processing {Count} pending outbox messages.", pendingMessages.Count);

        // Rent an array from ArrayPool to avoid Heap allocation
        var rentedArray = ArrayPool<OutboxMessage>.Shared.Rent(pendingMessages.Count);
        try
        {
            // Copy messages to rented array
            for (int i = 0; i < pendingMessages.Count; i++)
            {
                rentedArray[i] = pendingMessages[i];
            }

            for (int i = 0; i < pendingMessages.Count; i++)
            {
                var message = rentedArray[i];

                try
                {
                    var eventType = GetEventType(message.Type);
                    if (eventType != null)
                    {
                        var domainEvent = JsonSerializer.Deserialize(message.Payload, eventType);
                        if (domainEvent != null)
                        {
                            // Wrap the domain event in DomainEventNotification<T> dynamically
                            var notificationType = typeof(DomainEventNotification<>).MakeGenericType(eventType);
                            var notification = Activator.CreateInstance(notificationType, domainEvent);

                            if (notification is INotification mediatrNotification)
                            {
                                await mediator.Publish(mediatrNotification, ct);
                            }
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Unknown event type: {Type}", message.Type);
                    }

                    await outboxRepository.MarkAsSentAsync(message.Id, ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process OutboxMessage with ID {Id}.", message.Id);
                }
            }

            // Commit marked as sent updates
            await unitOfWork.SaveChangesAsync(ct);
        }
        finally
        {
            // Clear reference before returning to pool
            for (int i = 0; i < pendingMessages.Count; i++)
            {
                rentedArray[i] = null!;
            }
            ArrayPool<OutboxMessage>.Shared.Return(rentedArray);
        }
    }

    private Type? GetEventType(string typeName)
    {
        return typeName switch
        {
            nameof(OrderCreatedEvent) => typeof(OrderCreatedEvent),
            nameof(OrderPaidEvent) => typeof(OrderPaidEvent),
            nameof(OrderCancelledEvent) => typeof(OrderCancelledEvent),
            _ => null
        };
    }
}
