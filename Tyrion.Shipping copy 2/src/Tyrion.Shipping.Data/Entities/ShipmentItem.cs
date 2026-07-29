using Tyrion.Core.Data.Entities;

namespace Tyrion.Shipping.Data.Entities
{
    public class ShipmentItem : BaseEntity
    {
        public int ShipmentId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public int WarehouseId { get; set; }
    }
}
