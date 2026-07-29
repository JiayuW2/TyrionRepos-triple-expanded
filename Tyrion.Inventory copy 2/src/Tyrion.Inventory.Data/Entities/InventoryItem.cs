using Tyrion.Core.Data.Entities;

namespace Tyrion.Inventory.Data.Entities
{
    public class InventoryItem : BaseEntity
    {
        public int ProductId { get; set; }

        public int WarehouseId { get; set; }

        public int QuantityOnHand { get; set; }

        public int QuantityReserved { get; set; }

        public int ReorderPoint { get; set; }

        public int ReorderQuantity { get; set; }
    }
}
