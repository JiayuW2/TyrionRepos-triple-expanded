using Tyrion.Core.Data.Entities;

namespace Tyrion.Inventory.Data.Entities
{
    public class StockMovement : BaseEntity
    {
        public int ProductId { get; set; }

        public int WarehouseId { get; set; }

        public int Quantity { get; set; }

        public string MovementType { get; set; }

        public string Reference { get; set; }

        public string Notes { get; set; }
    }
}
