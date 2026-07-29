using System;
using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Inventory.Data.Entities;

namespace Tyrion.Inventory.Data.Interfaces
{
    public interface IStockMovementRepository : IRepository<StockMovement>
    {
        IEnumerable<StockMovement> GetByProduct(int productId);

        IEnumerable<StockMovement> GetByWarehouse(int warehouseId);

        IEnumerable<StockMovement> GetByDateRange(DateTime startDate, DateTime endDate);
    }
}
