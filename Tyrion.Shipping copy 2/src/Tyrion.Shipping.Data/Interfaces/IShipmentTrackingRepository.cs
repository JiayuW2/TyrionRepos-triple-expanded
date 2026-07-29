using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Shipping.Data.Entities;

namespace Tyrion.Shipping.Data.Interfaces
{
    public interface IShipmentTrackingRepository : IRepository<ShipmentTracking>
    {
        IEnumerable<ShipmentTracking> GetByShipment(int shipmentId);
    }
}
