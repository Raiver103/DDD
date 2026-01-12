using DDD.Domain;

namespace DDD.Infrastructure
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        // static важен! Чтобы лист не очищался при каждом новом запросе к API
        private static readonly List<Order> _store = new();

        public void Save(Order order)
        {
            var existing = _store.FirstOrDefault(x => x.Id == order.Id);
            if (existing != null)
            {
                _store.Remove(existing);
            }
            _store.Add(order);
        }

        public Order? GetById(Guid id)
        {
            return _store.FirstOrDefault(x => x.Id == id);
        }
    }
}
