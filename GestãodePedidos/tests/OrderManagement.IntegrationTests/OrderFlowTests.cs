using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Auth.Commands.Login;
using OrderManagement.Application.Auth.Common;
using OrderManagement.Application.Customers.Commands.CreateCustomer;
using OrderManagement.Application.Orders.Commands.CreateOrder;
using OrderManagement.Application.Products.Commands.CreateProduct;
using OrderManagement.Domain.ValueObjects;
using OrderManagement.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using Xunit;

namespace OrderManagement.IntegrationTests;

public class OrderFlowTests : IntegrationTestBase
{
    [Fact]
    public async Task CompleteOrderFlow_ShouldSucceed_AndOutboxShouldPublish()
    {
        // 1. Setup WireMock expectations for external services
        // Mock Stock API
        WireMockServer
            .Given(Request.Create().WithPath("/api/stock/reserve").UsingPost())
            .RespondWith(Response.Create().WithStatusCode(200));

        // Mock Payment API
        WireMockServer
            .Given(Request.Create().WithPath("/api/payments").UsingPost())
            .RespondWith(Response.Create().WithStatusCode(200));

        // 2. Login as the default admin user seeded at startup
        var loginResponse = await Client.PostAsJsonAsync("/api/auth/login", new LoginCommand("admin@example.com", "Password123!"));
        loginResponse.EnsureSuccessStatusCode();
        var token = await loginResponse.Content.ReadFromJsonAsync<TokenResponse>();
        token.Should().NotBeNull();
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);

        // 3. Create a Customer via the API
        var customerCommand = new CreateCustomerCommand("John Doe", "john@example.com", "Main St 123", "New York", "10001");
        var customerResponse = await Client.PostAsJsonAsync("/api/customers", customerCommand);
        customerResponse.EnsureSuccessStatusCode();
        var customerId = await customerResponse.Content.ReadFromJsonAsync<Guid>();
        customerId.Should().NotBeEmpty();

        // 4. Create a Product via the API
        var productCommand = new CreateProductCommand("Laptop", "Super fast laptop", 1500.00m, "BRL", 10);
        var productResponse = await Client.PostAsJsonAsync("/api/products", productCommand);
        productResponse.EnsureSuccessStatusCode();
        var productId = await productResponse.Content.ReadFromJsonAsync<Guid>();
        productId.Should().NotBeEmpty();

        // 5. Create an Order via the API
        var orderCommand = new CreateOrderCommand(
            customerId,
            "BRL",
            new List<CreateOrderItemCommand> { new CreateOrderItemCommand(productId, 1) }
        );
        var orderResponse = await Client.PostAsJsonAsync("/api/orders", orderCommand);
        orderResponse.EnsureSuccessStatusCode();
        var orderId = await orderResponse.Content.ReadFromJsonAsync<Guid>();
        orderId.Should().NotBeEmpty();

        // 6. Pay the Order via the API (should trigger external Payment call and queue Outbox message)
        var payRequest = new HttpRequestMessage(HttpMethod.Put, $"/api/orders/{orderId}/pay");
        var idempotencyKey = $"pay-test-{orderId}";
        payRequest.Headers.Add("Idempotency-Key", idempotencyKey);
        var payResponse = await Client.SendAsync(payRequest);
        payResponse.EnsureSuccessStatusCode();

        // 7. Verify the Order status turns to Paid and stock is decremented
        // Wait for the Outbox worker to pick up and process the message (up to 7 seconds)
        await Task.Delay(6000);

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
        order.Should().NotBeNull();
        order!.Status.Should().Be(OrderStatus.Paid);

        // Verify product stock is decremented in DB
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId);
        product.Should().NotBeNull();
        product!.StockQuantity.Should().Be(9);

        // 8. Verify the audit log exists
        var auditLogs = await db.AuditLogs.ToListAsync();
        auditLogs.Should().NotBeEmpty();
        auditLogs.Should().Contain(log => log.Entity == "Customer" && log.Action == "Added");
        auditLogs.Should().Contain(log => log.Entity == "Product" && log.Action == "Added");
        auditLogs.Should().Contain(log => log.Entity == "Order" && log.Action == "Added");
    }
}
