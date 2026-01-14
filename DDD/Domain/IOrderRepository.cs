using System;
using System.Collections.Generic;

namespace DDD.Domain
{
    public interface IOrderRepository
    {
        void Save(Order order);
        Order? GetById(Guid id);
        List<Order> GetAll();
    }
}
