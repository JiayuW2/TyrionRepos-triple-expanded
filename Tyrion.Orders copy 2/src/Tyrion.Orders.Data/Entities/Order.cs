using System;
using Tyrion.Core.Data.Entities;

namespace Tyrion.Orders.Data.Entities
{
    public class Order : BaseEntity
    {
        public int CustomerId { get; set; }

        public string OrderNumber { get; set; }

        public DateTime OrderDate { get; set; }

        public string Status { get; set; }

        public decimal SubTotal { get; set; }

        public decimal Tax { get; set; }

        public decimal ShippingCost { get; set; }

        public decimal Total { get; set; }

        public string ShippingStreet { get; set; }

        public string ShippingCity { get; set; }

        public string ShippingState { get; set; }

        public string ShippingZipCode { get; set; }

        public string ShippingCountry { get; set; }
    }
}
