using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Application.Orders.Commands.CreateOrder;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Infrastructure.ExternalServices;

public class StockService : IStockService
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly HttpClient _httpClient;

    public StockService(IProductRepository productRepository, IUnitOfWork unitOfWork, HttpClient httpClient)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _httpClient = httpClient;
    }

    public async Task ReserveAsync(IEnumerable<CreateOrderItemCommand> items, CancellationToken ct)
    {
        // 1. Contact external partner/supplier Stock API
        var stockItems = new List<object>();
        foreach (var item in items)
        {
            stockItems.Add(new { productId = item.ProductId, quantity = item.Quantity });
        }

        var response = await _httpClient.PostAsJsonAsync("/api/stock/reserve", stockItems, ct);
        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                throw new InsufficientStockException(Guid.Empty, 0, 0); // General stock validation error
            }
            response.EnsureSuccessStatusCode(); // Throws HttpRequestException for Polly to retry
        }

        // 2. Perform local database stock updates
        foreach (var item in items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId, ct);
            if (product == null)
            {
                throw new ProductNotFoundException(item.ProductId);
            }

            if (product.StockQuantity < item.Quantity)
            {
                throw new InsufficientStockException(product.Id, item.Quantity, product.StockQuantity);
            }

            product.RemoveStock(item.Quantity);
            _productRepository.Update(product);
        }

        // Commits stock updates atomically
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
