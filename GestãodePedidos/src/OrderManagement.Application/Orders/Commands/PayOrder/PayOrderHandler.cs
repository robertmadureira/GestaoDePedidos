using MediatR;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Events;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Repositories;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Orders.Commands.PayOrder;

public class PayOrderHandler : IRequestHandler<PayOrderCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentService _paymentService;
    private readonly IOutboxRepository _outboxRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PayOrderHandler(
        IOrderRepository orderRepository,
        IPaymentService paymentService,
        IOutboxRepository outboxRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _paymentService = paymentService;
        _outboxRepository = outboxRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(PayOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id, cancellationToken);
        if (order == null)
        {
            throw new OrderNotFoundException(request.Id);
        }

        // 1. Call external PaymentService
        await _paymentService.ProcessPaymentAsync(
            order.Id,
            order.TotalAmount.Amount,
            order.TotalAmount.Currency,
            request.IdempotencyKey,
            cancellationToken
        );

        // 2. Mark order as paid (updates state and generates Domain Event)
        order.MarkAsPaid();

        // 3. Create Outbox message inside the same transaction
        var outboxMessage = new OutboxMessage(
            Guid.NewGuid(),
            nameof(OrderPaidEvent),
            JsonSerializer.Serialize(new OrderPaidEvent(order.Id)),
            request.IdempotencyKey
        );

        await _outboxRepository.AddAsync(outboxMessage, cancellationToken);
        _orderRepository.Update(order);
        
        // 4. Save changes atomically
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
