using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Application.Orders.Commands.CreateOrder;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Infrastructure.ExternalServices;

public class StockService : IStockService
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StockService(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ReserveAsync(IEnumerable<CreateOrderItemCommand> items, CancellationToken ct)
    {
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
