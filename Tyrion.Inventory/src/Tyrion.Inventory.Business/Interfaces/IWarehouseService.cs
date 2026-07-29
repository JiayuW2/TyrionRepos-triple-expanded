using System.Collections.Generic;
using Tyrion.Inventory.Data.Entities;

namespace Tyrion.Inventory.Business.Interfaces
{
    public interface IWarehouseService
    {
        Warehouse CreateWarehouse(Warehouse warehouse);

        Warehouse UpdateWarehouse(Warehouse warehouse);

        bool DeactivateWarehouse(int warehouseId);

        IEnumerable<Warehouse> GetActiveWarehouses();
    }
}
