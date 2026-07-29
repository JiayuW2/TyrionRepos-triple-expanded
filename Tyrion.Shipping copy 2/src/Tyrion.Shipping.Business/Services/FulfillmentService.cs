using System;
using System.Collections.Generic;
using System.Linq;
using Tyrion.Shipping.Business.Interfaces;
using Tyrion.Shipping.Data.Entities;
using Tyrion.Shipping.Data.Interfaces;

namespace Tyrion.Shipping.Business.Services
{
    public class FulfillmentService : IFulfillmentService
    {
        private readonly IShipmentRepository _shipmentRepository;
        private readonly IShipmentTrackingRepository _trackingRepository;

        public FulfillmentService(
            IShipmentRepository shipmentRepository,
            IShipmentTrackingRepository trackingRepository)
        {
            _shipmentRepository = shipmentRepository;
            _trackingRepository = trackingRepository;
        }

        public Shipment FulfillOrder(int orderId)
        {
            var existingShipments = _shipmentRepository.GetByOrder(orderId);
            if (existingShipments != null && existingShipments.Any())
            {
                var active = existingShipments.FirstOrDefault(s => s.Status != "Returned");
                if (active != null)
                {
                    throw new InvalidOperationException(
                        $"Order {orderId} already has an active shipment (ID: {active.Id}).");
                }
            }

            var shipment = new Shipment
            {
                OrderId = orderId,
                Status = "Pending",
                Carrier = "UPS",
                TrackingNumber = $"FL{DateTime.UtcNow.Ticks.ToString().Substring(10)}"
            };

            _shipmentRepository.Add(shipment);

            var tracking = new ShipmentTracking
            {
                ShipmentId = shipment.Id,
                Status = "Pending",
                Location = "Fulfillment Center",
                Timestamp = DateTime.UtcNow,
                Description = "Order received for fulfillment processing."
            };

            _trackingRepository.Add(tracking);

            return shipment;
        }

        public IEnumerable<Shipment> GetPendingFulfillments()
        {
            return _shipmentRepository.GetPendingShipments();
        }

        public string GetFulfillmentStatus(int orderId)
        {
            var shipments = _shipmentRepository.GetByOrder(orderId);
            if (shipments == null || !shipments.Any())
            {
                return "NotFound";
            }

            var latest = shipments.OrderByDescending(s => s.Id).First();
            return latest.Status;
        }
    }
}
