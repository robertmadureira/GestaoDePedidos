using OrderManagement.Application.Common.Interfaces;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Infrastructure.ExternalServices;

public class PaymentService : IPaymentService
{
    private readonly HttpClient _httpClient;

    public PaymentService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task ProcessPaymentAsync(Guid orderId, decimal amount, string currency, string idempotencyKey, CancellationToken ct)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/payments")
        {
            Content = JsonContent.Create(new
            {
                orderId = orderId,
                amount = amount,
                currency = currency
            })
        };

        request.Headers.Add("Idempotency-Key", idempotencyKey);

        var response = await _httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode(); // Throws HttpRequestException for Polly (Circuit Breaker)
    }
}
