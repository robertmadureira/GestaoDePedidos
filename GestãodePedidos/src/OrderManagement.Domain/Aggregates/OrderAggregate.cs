using OrderManagement.Domain.ValueObjects;
using OrderManagement.Domain.Events;

namespace OrderManagement.Domain.Entities;

public partial class Order
{
    public void AddItem(Guid productId, string productName, int quantity, Money unitPrice)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot add items to a non-pending order.");

        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem != null)
        {
            throw new InvalidOperationException("Product already exists in the order. Modify quantity instead.");
        }

        var orderItem = new OrderItem(Guid.NewGuid(), Id, productId, productName, quantity, unitPrice);
        _items.Add(orderItem);

        RecalculateTotalAmount();
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsPaid()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be marked as paid.");

        Status = OrderStatus.Paid;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new OrderPaidEvent(Id));
    }

    public void Cancel(string reason)
    {
        if (Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("The order is already cancelled.");

        if (Status == OrderStatus.Paid)
            throw new InvalidOperationException("Paid orders cannot be cancelled.");

        Status = OrderStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new OrderCancelledEvent(Id, reason));
    }

    private void RecalculateTotalAmount()
    {
        if (!_items.Any())
        {
            TotalAmount = Money.Zero(TotalAmount.Currency);
            return;
        }

        var currency = _items.First().UnitPrice.Currency;
        var total = _items.Sum(item => item.TotalPrice.Amount);
        TotalAmount = new Money(total, currency);
    }
}
