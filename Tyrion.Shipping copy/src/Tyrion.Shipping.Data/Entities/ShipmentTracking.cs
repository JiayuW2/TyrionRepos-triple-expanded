using System;
using Tyrion.Core.Data.Entities;

namespace Tyrion.Shipping.Data.Entities
{
    public class ShipmentTracking : BaseEntity
    {
        public int ShipmentId { get; set; }

        public string Status { get; set; }

        public string Location { get; set; }

        public DateTime Timestamp { get; set; }

        public string Description { get; set; }
    }
}
