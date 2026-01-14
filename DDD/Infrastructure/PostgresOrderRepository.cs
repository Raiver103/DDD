using DDD.Domain;
using Microsoft.EntityFrameworkCore;

namespace DDD.Infrastructure
{
    public class PostgresOrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _context;

        public PostgresOrderRepository(OrderDbContext context)
        {
            _context = context;
        }

        public void Save(Order order)
        {
            var existsLocally = _context.Orders.Local.Any(o => o.Id == order.Id);

            if (!existsLocally)
            {
                _context.Orders.Add(order);
            }

            _context.SaveChanges();
        }

        public Order? GetById(Guid id)
        {
            return _context.Orders
                .Include(x => x.Items)
                .FirstOrDefault(x => x.Id == id);
        }

        public List<Order> GetAll()
        {
            return _context.Orders
                .Include(x => x.Items) 
                .AsNoTracking()
                .ToList();
        }
    }
}
