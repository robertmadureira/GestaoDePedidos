using MediatR;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Orders.Commands.CreateOrder;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IStockService _stockService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderHandler(
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        IOrderRepository orderRepository,
        IStockService stockService,
        IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _orderRepository = orderRepository;
        _stockService = stockService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer == null)
        {
            throw new CustomerNotFoundException(request.CustomerId);
        }

        // 1. Reserve stock (it will throw InsufficientStockException if unavailable)
        await _stockService.ReserveAsync(request.Items, cancellationToken);

        // 2. Instantiate new Order aggregate
        var orderId = Guid.NewGuid();
        var order = new Order(orderId, request.CustomerId, request.Currency);

        // 3. Add items to Order aggregate
        foreach (var item in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId, cancellationToken);
            if (product != null)
            {
                order.AddItem(item.ProductId, product.Name, item.Quantity, product.Price);
            }
        }

        await _orderRepository.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return orderId;
    }
}
