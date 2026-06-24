using MediatR;
using OrderManagement.Domain.Events;

namespace OrderManagement.Application.Common.Events;

public record DomainEventNotification<TEvent>(TEvent Event) : INotification where TEvent : IDomainEvent;
