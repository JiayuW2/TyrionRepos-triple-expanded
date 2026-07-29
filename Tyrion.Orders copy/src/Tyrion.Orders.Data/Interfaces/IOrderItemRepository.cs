using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Orders.Data.Entities;

namespace Tyrion.Orders.Data.Interfaces
{
    public interface IOrderItemRepository : IRepository<OrderItem>
    {
        IEnumerable<OrderItem> GetByOrder(int orderId);
    }
}
