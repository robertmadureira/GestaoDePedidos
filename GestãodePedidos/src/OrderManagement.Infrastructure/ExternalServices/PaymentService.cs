using OrderManagement.Application.Common.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Infrastructure.ExternalServices;

public class PaymentService : IPaymentService
{
    public async Task ProcessPaymentAsync(Guid orderId, decimal amount, string currency, string idempotencyKey, CancellationToken ct)
    {
        // Simulate external payment gateway processing delay
        await Task.Delay(100, ct);

        // In Marco 2 we simulate success. Resilience and integrations will be added in Marco 3.
    }
}
