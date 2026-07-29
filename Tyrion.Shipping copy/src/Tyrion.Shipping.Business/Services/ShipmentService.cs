using System;
using System.Collections.Generic;
using Tyrion.Shipping.Business.Interfaces;
using Tyrion.Shipping.Business.Models;
using Tyrion.Shipping.Data.Entities;
using Tyrion.Shipping.Data.Interfaces;

namespace Tyrion.Shipping.Business.Services
{
    public class ShipmentService : IShipmentService
    {
        private readonly IShipmentRepository _shipmentRepository;
        private readonly IShipmentTrackingRepository _trackingRepository;

        public ShipmentService(
            IShipmentRepository shipmentRepository,
            IShipmentTrackingRepository trackingRepository)
        {
            _shipmentRepository = shipmentRepository;
            _trackingRepository = trackingRepository;
        }

        public Shipment CreateShipment(CreateShipmentModel model)
        {
            var shipment = new Shipment
            {
                OrderId = model.OrderId,
                Carrier = model.Carrier,
                Status = "Pending",
                TrackingNumber = GenerateTrackingNumber(model.Carrier)
            };

            _shipmentRepository.Add(shipment);

            var tracking = new ShipmentTracking
            {
                ShipmentId = shipment.Id,
                Status = "Pending",
                Location = "Origin Warehouse",
                Timestamp = DateTime.UtcNow,
                Description = "Shipment created and awaiting pickup."
            };

            _trackingRepository.Add(tracking);

            return shipment;
        }

        public void UpdateTracking(int shipmentId, string status, string location, string description)
        {
            var shipment = _shipmentRepository.GetById(shipmentId);
            if (shipment == null)
            {
                throw new InvalidOperationException($"Shipment with ID {shipmentId} not found.");
            }

            shipment.Status = status;

            if (status == "PickedUp" && !shipment.ShippedDate.HasValue)
            {
                shipment.ShippedDate = DateTime.UtcNow;
            }

            _shipmentRepository.Update(shipment);

            var tracking = new ShipmentTracking
            {
                ShipmentId = shipmentId,
                Status = status,
                Location = location,
                Timestamp = DateTime.UtcNow,
                Description = description
            };

            _trackingRepository.Add(tracking);
        }

        public void MarkDelivered(int shipmentId)
        {
            var shipment = _shipmentRepository.GetById(shipmentId);
            if (shipment == null)
            {
                throw new InvalidOperationException($"Shipment with ID {shipmentId} not found.");
            }

            shipment.Status = "Delivered";
            shipment.ActualDelivery = DateTime.UtcNow;
            _shipmentRepository.Update(shipment);

            var tracking = new ShipmentTracking
            {
                ShipmentId = shipmentId,
                Status = "Delivered",
                Location = "Destination",
                Timestamp = DateTime.UtcNow,
                Description = "Package has been delivered."
            };

            _trackingRepository.Add(tracking);
        }

        public IEnumerable<Shipment> GetByOrder(int orderId)
        {
            return _shipmentRepository.GetByOrder(orderId);
        }

        public Shipment GetByTrackingNumber(string trackingNumber)
        {
            return _shipmentRepository.GetByTrackingNumber(trackingNumber);
        }

        public ShippingRateModel CalculateShippingCost(string carrier, decimal weight, string serviceLevel)
        {
            decimal baseRate;
            int estimatedDays;

            switch (carrier)
            {
                case "UPS":
                    baseRate = 5.99m;
                    estimatedDays = 5;
                    break;
                case "FedEx":
                    baseRate = 6.99m;
                    estimatedDays = 3;
                    break;
                case "USPS":
                    baseRate = 3.99m;
                    estimatedDays = 7;
                    break;
                case "DHL":
                    baseRate = 7.99m;
                    estimatedDays = 4;
                    break;
                default:
                    baseRate = 5.99m;
                    estimatedDays = 5;
                    break;
            }

            if (serviceLevel == "Express")
            {
                baseRate *= 2.0m;
                estimatedDays = Math.Max(1, estimatedDays / 2);
            }
            else if (serviceLevel == "Overnight")
            {
                baseRate *= 3.5m;
                estimatedDays = 1;
            }

            decimal cost = baseRate + (weight * 0.50m);

            return new ShippingRateModel
            {
                Carrier = carrier,
                Cost = cost,
                EstimatedDays = estimatedDays,
                ServiceLevel = serviceLevel
            };
        }

        private string GenerateTrackingNumber(string carrier)
        {
            var prefix = carrier.Substring(0, 2).ToUpper();
            var timestamp = DateTime.UtcNow.Ticks.ToString().Substring(10);
            return $"{prefix}{timestamp}";
        }
    }
}
