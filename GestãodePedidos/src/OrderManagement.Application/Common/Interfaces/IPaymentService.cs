using System;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Common.Interfaces;

public interface IPaymentService
{
    Task ProcessPaymentAsync(Guid orderId, decimal amount, string currency, string idempotencyKey, CancellationToken ct);
}
