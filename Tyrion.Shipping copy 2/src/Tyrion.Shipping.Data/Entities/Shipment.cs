using System;
using Tyrion.Core.Data.Entities;

namespace Tyrion.Shipping.Data.Entities
{
    public class Shipment : BaseEntity
    {
        public int OrderId { get; set; }

        public string TrackingNumber { get; set; }

        /// <summary>
        /// Carrier: "UPS", "FedEx", "USPS", "DHL"
        /// </summary>
        public string Carrier { get; set; }

        /// <summary>
        /// Status: "Pending", "PickedUp", "InTransit", "OutForDelivery", "Delivered", "Returned"
        /// </summary>
        public string Status { get; set; }

        public DateTime? ShippedDate { get; set; }

        public DateTime? EstimatedDelivery { get; set; }

        public DateTime? ActualDelivery { get; set; }

        public decimal Weight { get; set; }

        public decimal Cost { get; set; }
    }
}
