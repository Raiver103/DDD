using DDD.Domain.ValueObjects;

namespace DDD.Domain
{
    public class Order
    {
        public Guid Id { get; }
        public Guid CustomerId { get; } 
        public Address ShippingAddress { get; private set; }
        public OrderStatus Status { get; private set; }

        private readonly List<OrderItem> _items = new();
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        public Order(Guid customerId, Address address)
        {
            Id = Guid.NewGuid();
            CustomerId = customerId;
            ShippingAddress = address;
            Status = OrderStatus.New;
        }

        protected Order() { }

        public void AddItem(string productName, decimal price, string currency, int quantity)
        {
            if (Status != OrderStatus.New)
                throw new InvalidOperationException("You cannot change an order if it has already been paid for.");

            var money = new Money(price, currency);

            var existingItem = _items.FirstOrDefault(i => i.ProductName == productName);
            if (existingItem != null)
            {
                if (existingItem.Price.Currency != currency)
                    throw new Exception("The product currency does not match!");

                existingItem.AddQuantity(quantity);
            }
            else
            {
                _items.Add(new OrderItem(productName, money, quantity));
            }
        }

        public Money GetTotal()
        {
            if (_items.Count == 0) return Money.Zero("RUB");

            var currency = _items.First().Price.Currency;
            var total = Money.Zero(currency);

            foreach (var item in _items)
            {
                total += item.CalculateTotal(); 
            }
            return total;
        }

        public void Pay()
        {
            if (_items.Count == 0) throw new InvalidOperationException("You cannot pay for an empty order");
            Status = OrderStatus.Paid;
        }
    }
}
