using System;

namespace Tyrion.Orders.Business.Models
{
    public class OrderSummaryModel
    {
        public string OrderNumber { get; set; }

        public string Status { get; set; }

        public decimal Total { get; set; }

        public int ItemCount { get; set; }

        public DateTime OrderDate { get; set; }
    }
}
