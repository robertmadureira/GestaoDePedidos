using FluentAssertions;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Events;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.UnitTests;

public class DomainTests
{
    [Fact]
    public void Money_ShouldInitializeAndPerformArithmeticCorrectly()
    {
        // Arrange & Act
        var moneyBrl = new Money(150.50m, "BRL");
        var moneyBrl2 = new Money(50.25m, "BRL");
        var moneyUsd = new Money(10m, "USD");

        // Assert
        moneyBrl.Amount.Should().Be(150.50m);
        moneyBrl.Currency.Should().Be("BRL");

        var sum = moneyBrl.Add(moneyBrl2);
        sum.Amount.Should().Be(200.75m);

        var product = moneyBrl2.Multiply(3);
        product.Amount.Should().Be(150.75m);

        Action addDifferentCurrencies = () => moneyBrl.Add(moneyUsd);
        addDifferentCurrencies.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Address_ShouldStoreValuesCorrectly()
    {
        // Arrange & Act
        var address = new Address("Rua das Flores, 123", "São Paulo", "01000-000");

        // Assert
        address.Street.Should().Be("Rua das Flores, 123");
        address.City.Should().Be("São Paulo");
        address.ZipCode.Should().Be("01000-000");
    }

    [Fact]
    public void Customer_ShouldInitializeAndUpdateCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var address = new Address("Rua A", "Cidade A", "12345");

        // Act
        var customer = new Customer(id, "João Silva", "joao@email.com", address);

        // Assert
        customer.Id.Should().Be(id);
        customer.Name.Should().Be("João Silva");
        customer.Email.Should().Be("joao@email.com");
        customer.Address.Should().Be(address);

        // Act - Update
        customer.Update("João de Souza", "joao.souza@email.com", null);

        // Assert - Update
        customer.Name.Should().Be("João de Souza");
        customer.Email.Should().Be("joao.souza@email.com");
        customer.Address.Should().BeNull();

        // Exceptions
        Action createEmptyName = () => new Customer(Guid.NewGuid(), "", "joao@email.com", null);
        createEmptyName.Should().Throw<ArgumentException>();

        Action updateEmptyEmail = () => customer.Update("João", "", null);
        updateEmptyEmail.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Product_ShouldManageStockAndPropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var price = new Money(99.90m, "BRL");

        // Act
        var product = new Product(id, "Teclado Mecânico", "Teclado RGB Switch Blue", price, 10);

        // Assert
        product.Id.Should().Be(id);
        product.Name.Should().Be("Teclado Mecânico");
        product.Price.Should().Be(price);
        product.StockQuantity.Should().Be(10);

        // Add Stock
        product.AddStock(5);
        product.StockQuantity.Should().Be(15);

        // Remove Stock
        product.RemoveStock(3);
        product.StockQuantity.Should().Be(12);

        // Exceptions
        Action removeTooMuch = () => product.RemoveStock(20);
        removeTooMuch.Should().Throw<InvalidOperationException>();

        Action addNegative = () => product.AddStock(-1);
        addNegative.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Order_ShouldInitializeWithCreatedEventAndPendingStatus()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var customerId = Guid.NewGuid();

        // Act
        var order = new Order(orderId, customerId, "BRL");

        // Assert
        order.Id.Should().Be(orderId);
        order.CustomerId.Should().Be(customerId);
        order.Status.Should().Be(OrderStatus.Pending);
        order.TotalAmount.Amount.Should().Be(0);
        order.TotalAmount.Currency.Should().Be("BRL");
        order.Items.Should().BeEmpty();

        order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderCreatedEvent>();
    }

    [Fact]
    public void Order_ShouldAddItemAndRecalculateTotal()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), Guid.NewGuid(), "BRL");
        var productId = Guid.NewGuid();
        var price = new Money(50.00m, "BRL");

        // Act
        order.AddItem(productId, "Mouse Gamer", 2, price);

        // Assert
        order.Items.Should().ContainSingle();
        var item = order.Items.First();
        item.ProductId.Should().Be(productId);
        item.ProductName.Should().Be("Mouse Gamer");
        item.Quantity.Should().Be(2);
        item.UnitPrice.Should().Be(price);
        item.TotalPrice.Amount.Should().Be(100.00m);

        order.TotalAmount.Amount.Should().Be(100.00m);
    }

    [Fact]
    public void Order_ShouldMarkAsPaidAndRaiseEvent()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), Guid.NewGuid(), "BRL");
        order.AddItem(Guid.NewGuid(), "Fone Ouvido", 1, new Money(120.00m, "BRL"));
        order.ClearDomainEvents();

        // Act
        order.MarkAsPaid();

        // Assert
        order.Status.Should().Be(OrderStatus.Paid);
        order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderPaidEvent>();
    }

    [Fact]
    public void Order_ShouldCancelAndRaiseEvent()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), Guid.NewGuid(), "BRL");
        order.ClearDomainEvents();

        // Act
        order.Cancel("Cliente desistiu");

        // Assert
        order.Status.Should().Be(OrderStatus.Cancelled);
        order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderCancelledEvent>();
    }

    [Fact]
    public void Order_ShouldThrowExceptionOnInvalidStateTransitions()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), Guid.NewGuid(), "BRL");
        order.AddItem(Guid.NewGuid(), "Item", 1, new Money(10.00m, "BRL"));
        order.MarkAsPaid();

        // Act & Assert
        Action cancelPaidOrder = () => order.Cancel("Cancel paid");
        cancelPaidOrder.Should().Throw<InvalidOperationException>();

        Action addItemToPaidOrder = () => order.AddItem(Guid.NewGuid(), "Item 2", 1, new Money(5.00m, "BRL"));
        addItemToPaidOrder.Should().Throw<InvalidOperationException>();
    }
}
