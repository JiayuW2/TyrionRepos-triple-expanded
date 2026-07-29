using System.Collections.Generic;
using Tyrion.Shipping.Business.Models;
using Tyrion.Shipping.Data.Entities;

namespace Tyrion.Shipping.Business.Interfaces
{
    public interface IShipmentService
    {
        Shipment CreateShipment(CreateShipmentModel model);

        void UpdateTracking(int shipmentId, string status, string location, string description);

        void MarkDelivered(int shipmentId);

        IEnumerable<Shipment> GetByOrder(int orderId);

        Shipment GetByTrackingNumber(string trackingNumber);

        ShippingRateModel CalculateShippingCost(string carrier, decimal weight, string serviceLevel);
    }
}
