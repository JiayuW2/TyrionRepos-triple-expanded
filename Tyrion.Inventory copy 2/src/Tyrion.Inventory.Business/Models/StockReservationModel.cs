namespace Tyrion.Inventory.Business.Models
{
    public class StockReservationModel
    {
        public int ProductId { get; set; }

        public int WarehouseId { get; set; }

        public int Quantity { get; set; }

        public string Reference { get; set; }
    }
}
