using FluentValidation;

namespace OrderManagement.Application.Orders.Commands.PayOrder;

public class PayOrderValidator : AbstractValidator<PayOrderCommand>
{
    public PayOrderValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Order ID is required.");

        RuleFor(x => x.IdempotencyKey)
            .NotEmpty().WithMessage("Idempotency key is required.");
    }
}
