using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Inventory.Data.Entities;

namespace Tyrion.Inventory.Data.Interfaces
{
    public interface IInventoryRepository : IRepository<InventoryItem>
    {
        IEnumerable<InventoryItem> GetByProduct(int productId);

        IEnumerable<InventoryItem> GetByWarehouse(int warehouseId);

        IEnumerable<InventoryItem> GetLowStockItems();
    }
}
