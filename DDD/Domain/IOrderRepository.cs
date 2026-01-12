namespace DDD.Domain
{
    public interface IOrderRepository
    {
        void Save(Order order);
        Order? GetById(Guid id);
    }
}
