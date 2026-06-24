namespace OrderManagement.Domain.ValueObjects;

public record Money(decimal Amount, string Currency = "BRL")
{
    public static Money Zero(string currency = "BRL") => new(0, currency);

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new ArgumentException("Cannot add money of different currencies.");
        return this with { Amount = Amount + other.Amount };
    }

    public Money Multiply(int quantity)
    {
        return this with { Amount = Amount * quantity };
    }
}
