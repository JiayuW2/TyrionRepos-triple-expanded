using System.Collections.Generic;

namespace Tyrion.Orders.Business.Models
{
    public class PlaceOrderModel
    {
        public int CustomerId { get; set; }

        public List<OrderItemModel> Items { get; set; }

        public string ShippingStreet { get; set; }

        public string ShippingCity { get; set; }

        public string ShippingState { get; set; }

        public string ShippingZipCode { get; set; }

        public string ShippingCountry { get; set; }
    }
}
