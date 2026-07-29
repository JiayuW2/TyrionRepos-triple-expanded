using System.Collections.Generic;
using Tyrion.Inventory.Business.Models;
using Tyrion.Inventory.Data.Entities;

namespace Tyrion.Inventory.Business.Interfaces
{
    public interface IInventoryService
    {
        int CheckStock(int productId, int warehouseId);

        bool ReserveStock(StockReservationModel reservation);

        bool ReleaseStock(StockReservationModel reservation);

        bool AdjustStock(int productId, int warehouseId, int quantity, string notes);

        IEnumerable<InventoryItem> GetLowStockItems();

        bool TransferStock(StockTransferModel transfer);
    }
}
