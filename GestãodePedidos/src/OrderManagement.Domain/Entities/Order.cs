using OrderManagement.Domain.ValueObjects;
using OrderManagement.Domain.Events;

namespace OrderManagement.Domain.Entities;

public partial class Order
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Money TotalAmount { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    // Required for EF Core
    private Order() { }

    public Order(Guid id, Guid customerId, string currency = "BRL")
    {
        Id = id;
        CustomerId = customerId;
        Status = OrderStatus.Pending;
        TotalAmount = Money.Zero(currency);
        CreatedAt = DateTime.UtcNow;

        AddDomainEvent(new OrderCreatedEvent(Id, CustomerId, TotalAmount.Amount));
    }

    public void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
