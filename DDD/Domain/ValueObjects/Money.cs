namespace DDD.Domain.ValueObjects
{
    public record Money(decimal Amount, string Currency)
    {
        public static Money operator +(Money a, Money b)
        {
            if (a.Currency != b.Currency)
                throw new InvalidOperationException("You can't add different currencies together!");

            return new Money(a.Amount + b.Amount, a.Currency);
        }

        public static Money Zero(string currency) => new(0, currency);
    }
}
