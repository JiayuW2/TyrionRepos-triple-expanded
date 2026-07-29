using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Inventory.Data.Entities;

namespace Tyrion.Inventory.Data.Interfaces
{
    public interface IWarehouseRepository : IRepository<Warehouse>
    {
        IEnumerable<Warehouse> GetActiveWarehouses();

        Warehouse GetByCode(string code);
    }
}
