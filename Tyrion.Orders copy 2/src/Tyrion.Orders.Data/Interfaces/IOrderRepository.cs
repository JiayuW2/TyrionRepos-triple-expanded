using System;
using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Orders.Data.Entities;

namespace Tyrion.Orders.Data.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        IEnumerable<Order> GetByCustomer(int customerId);

        Order GetByOrderNumber(string orderNumber);

        IEnumerable<Order> GetByStatus(string status);

        IEnumerable<Order> GetByDateRange(DateTime startDate, DateTime endDate);
    }
}
