namespace Tyrion.Inventory.Business.Models
{
    public class StockTransferModel
    {
        public int ProductId { get; set; }

        public int SourceWarehouseId { get; set; }

        public int DestinationWarehouseId { get; set; }

        public int Quantity { get; set; }

        public string Notes { get; set; }
    }
}
