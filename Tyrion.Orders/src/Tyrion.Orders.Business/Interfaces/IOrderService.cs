using System.Collections.Generic;
using Tyrion.Orders.Business.Models;
using Tyrion.Orders.Data.Entities;

namespace Tyrion.Orders.Business.Interfaces
{
    public interface IOrderService
    {
        Order PlaceOrder(PlaceOrderModel model);

        void CancelOrder(int orderId, string cancelledBy);

        void UpdateOrderStatus(int orderId, string newStatus, string changedBy, string notes);

        IEnumerable<Order> GetByCustomer(int customerId);

        Order GetByOrderNumber(string orderNumber);

        IEnumerable<OrderStatusHistory> GetOrderHistory(int orderId);
    }
}
