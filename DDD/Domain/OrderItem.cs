using DDD.Domain.ValueObjects;

namespace DDD.Domain
{
    public class OrderItem
    {
        public Guid Id { get; }
        public string ProductName { get; }
        public Money Price { get; }
        public int Quantity { get; private set; } 

        public OrderItem(string productName, Money price, int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be > 0");

            Id = Guid.NewGuid();
            ProductName = productName;
            Price = price;
            Quantity = quantity;
        }

        protected OrderItem() { }

        public void AddQuantity(int amount)
        {
            Quantity += amount;
        }

        public Money CalculateTotal()
        {
            return new Money(Price.Amount * Quantity, Price.Currency);
        }
    }
}
