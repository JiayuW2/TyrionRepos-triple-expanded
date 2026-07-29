using System;
using System.Collections.Generic;
using System.Linq;
using Tyrion.Orders.Business.Interfaces;
using Tyrion.Orders.Business.Models;
using Tyrion.Orders.Data.Entities;
using Tyrion.Orders.Data.Interfaces;

namespace Tyrion.Orders.Business.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderItemRepository _orderItemRepository;

        public OrderService(IOrderRepository orderRepository, IOrderItemRepository orderItemRepository)
        {
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
        }

        public Order PlaceOrder(PlaceOrderModel model)
        {
            var order = new Order
            {
                CustomerId = model.CustomerId,
                OrderNumber = GenerateOrderNumber(),
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                ShippingStreet = model.ShippingStreet,
                ShippingCity = model.ShippingCity,
                ShippingState = model.ShippingState,
                ShippingZipCode = model.ShippingZipCode,
                ShippingCountry = model.ShippingCountry
            };

            decimal subTotal = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in model.Items)
            {
                var lineTotal = item.Quantity * item.UnitPrice;
                subTotal += lineTotal;

                orderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = lineTotal
                });
            }

            order.SubTotal = subTotal;
            order.Tax = subTotal * 0.08m;
            order.ShippingCost = subTotal > 100 ? 0 : 9.99m;
            order.Total = order.SubTotal + order.Tax + order.ShippingCost;

            _orderRepository.Add(order);

            foreach (var item in orderItems)
            {
                item.OrderId = order.Id;
                _orderItemRepository.Add(item);
            }

            return order;
        }

        public void CancelOrder(int orderId, string cancelledBy)
        {
            UpdateOrderStatus(orderId, "Cancelled", cancelledBy, "Order cancelled");
        }

        public void UpdateOrderStatus(int orderId, string newStatus, string changedBy, string notes)
        {
            var order = _orderRepository.GetById(orderId);
            if (order == null)
            {
                throw new InvalidOperationException($"Order with ID {orderId} not found.");
            }

            var history = new OrderStatusHistory
            {
                OrderId = orderId,
                FromStatus = order.Status,
                ToStatus = newStatus,
                ChangedBy = changedBy,
                Notes = notes
            };

            order.Status = newStatus;
            _orderRepository.Update(order);
        }

        public IEnumerable<Order> GetByCustomer(int customerId)
        {
            return _orderRepository.GetByCustomer(customerId);
        }

        public Order GetByOrderNumber(string orderNumber)
        {
            return _orderRepository.GetByOrderNumber(orderNumber);
        }

        public IEnumerable<OrderStatusHistory> GetOrderHistory(int orderId)
        {
            // Implementation would query order status history repository
            throw new NotImplementedException();
        }

        private string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
        }
    }
}
