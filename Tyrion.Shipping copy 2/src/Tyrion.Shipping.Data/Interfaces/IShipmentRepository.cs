using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Shipping.Data.Entities;

namespace Tyrion.Shipping.Data.Interfaces
{
    public interface IShipmentRepository : IRepository<Shipment>
    {
        IEnumerable<Shipment> GetByOrder(int orderId);

        Shipment GetByTrackingNumber(string trackingNumber);

        IEnumerable<Shipment> GetByStatus(string status);

        IEnumerable<Shipment> GetPendingShipments();
    }
}
