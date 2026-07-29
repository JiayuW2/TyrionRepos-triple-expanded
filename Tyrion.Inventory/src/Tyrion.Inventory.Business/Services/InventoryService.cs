using System;
using System.Collections.Generic;
using System.Linq;
using Tyrion.Inventory.Business.Interfaces;
using Tyrion.Inventory.Business.Models;
using Tyrion.Inventory.Data.Entities;
using Tyrion.Inventory.Data.Interfaces;

namespace Tyrion.Inventory.Business.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IStockMovementRepository _stockMovementRepository;

        public InventoryService(
            IInventoryRepository inventoryRepository,
            IStockMovementRepository stockMovementRepository)
        {
            _inventoryRepository = inventoryRepository;
            _stockMovementRepository = stockMovementRepository;
        }

        public int CheckStock(int productId, int warehouseId)
        {
            var items = _inventoryRepository.GetByProduct(productId);
            var item = items.FirstOrDefault(i => i.WarehouseId == warehouseId);
            return item != null ? item.QuantityOnHand - item.QuantityReserved : 0;
        }

        public bool ReserveStock(StockReservationModel reservation)
        {
            var items = _inventoryRepository.GetByProduct(reservation.ProductId);
            var item = items.FirstOrDefault(i => i.WarehouseId == reservation.WarehouseId);

            if (item == null || (item.QuantityOnHand - item.QuantityReserved) < reservation.Quantity)
            {
                return false;
            }

            item.QuantityReserved += reservation.Quantity;
            _inventoryRepository.Update(item);

            var movement = new StockMovement
            {
                ProductId = reservation.ProductId,
                WarehouseId = reservation.WarehouseId,
                Quantity = reservation.Quantity,
                MovementType = "Out",
                Reference = reservation.Reference,
                Notes = "Stock reserved"
            };
            _stockMovementRepository.Add(movement);

            return true;
        }

        public bool ReleaseStock(StockReservationModel reservation)
        {
            var items = _inventoryRepository.GetByProduct(reservation.ProductId);
            var item = items.FirstOrDefault(i => i.WarehouseId == reservation.WarehouseId);

            if (item == null || item.QuantityReserved < reservation.Quantity)
            {
                return false;
            }

            item.QuantityReserved -= reservation.Quantity;
            _inventoryRepository.Update(item);

            var movement = new StockMovement
            {
                ProductId = reservation.ProductId,
                WarehouseId = reservation.WarehouseId,
                Quantity = reservation.Quantity,
                MovementType = "In",
                Reference = reservation.Reference,
                Notes = "Stock released"
            };
            _stockMovementRepository.Add(movement);

            return true;
        }

        public bool AdjustStock(int productId, int warehouseId, int quantity, string notes)
        {
            var items = _inventoryRepository.GetByProduct(productId);
            var item = items.FirstOrDefault(i => i.WarehouseId == warehouseId);

            if (item == null)
            {
                return false;
            }

            item.QuantityOnHand += quantity;
            _inventoryRepository.Update(item);

            var movement = new StockMovement
            {
                ProductId = productId,
                WarehouseId = warehouseId,
                Quantity = quantity,
                MovementType = "Adjustment",
                Reference = string.Empty,
                Notes = notes
            };
            _stockMovementRepository.Add(movement);

            return true;
        }

        public IEnumerable<InventoryItem> GetLowStockItems()
        {
            return _inventoryRepository.GetLowStockItems();
        }

        public bool TransferStock(StockTransferModel transfer)
        {
            var sourceItems = _inventoryRepository.GetByProduct(transfer.ProductId);
            var sourceItem = sourceItems.FirstOrDefault(i => i.WarehouseId == transfer.SourceWarehouseId);

            if (sourceItem == null || (sourceItem.QuantityOnHand - sourceItem.QuantityReserved) < transfer.Quantity)
            {
                return false;
            }

            var destItems = _inventoryRepository.GetByProduct(transfer.ProductId);
            var destItem = destItems.FirstOrDefault(i => i.WarehouseId == transfer.DestinationWarehouseId);

            if (destItem == null)
            {
                return false;
            }

            sourceItem.QuantityOnHand -= transfer.Quantity;
            destItem.QuantityOnHand += transfer.Quantity;

            _inventoryRepository.Update(sourceItem);
            _inventoryRepository.Update(destItem);

            var outMovement = new StockMovement
            {
                ProductId = transfer.ProductId,
                WarehouseId = transfer.SourceWarehouseId,
                Quantity = transfer.Quantity,
                MovementType = "Transfer",
                Reference = string.Format("Transfer to Warehouse {0}", transfer.DestinationWarehouseId),
                Notes = transfer.Notes
            };
            _stockMovementRepository.Add(outMovement);

            var inMovement = new StockMovement
            {
                ProductId = transfer.ProductId,
                WarehouseId = transfer.DestinationWarehouseId,
                Quantity = transfer.Quantity,
                MovementType = "Transfer",
                Reference = string.Format("Transfer from Warehouse {0}", transfer.SourceWarehouseId),
                Notes = transfer.Notes
            };
            _stockMovementRepository.Add(inMovement);

            return true;
        }
    }
}
