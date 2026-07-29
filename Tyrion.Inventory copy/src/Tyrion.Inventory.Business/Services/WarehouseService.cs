using System;
using System.Collections.Generic;
using Tyrion.Inventory.Business.Interfaces;
using Tyrion.Inventory.Data.Entities;
using Tyrion.Inventory.Data.Interfaces;

namespace Tyrion.Inventory.Business.Services
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IWarehouseRepository _warehouseRepository;

        public WarehouseService(IWarehouseRepository warehouseRepository)
        {
            _warehouseRepository = warehouseRepository;
        }

        public Warehouse CreateWarehouse(Warehouse warehouse)
        {
            if (string.IsNullOrEmpty(warehouse.Name))
            {
                throw new ArgumentException("Warehouse name is required.", "name");
            }

            if (string.IsNullOrEmpty(warehouse.Code))
            {
                throw new ArgumentException("Warehouse code is required.", "code");
            }

            var existing = _warehouseRepository.GetByCode(warehouse.Code);
            if (existing != null)
            {
                throw new InvalidOperationException(
                    string.Format("A warehouse with code '{0}' already exists.", warehouse.Code));
            }

            warehouse.IsActive = true;
            _warehouseRepository.Add(warehouse);
            return warehouse;
        }

        public Warehouse UpdateWarehouse(Warehouse warehouse)
        {
            if (string.IsNullOrEmpty(warehouse.Name))
            {
                throw new ArgumentException("Warehouse name is required.", "name");
            }

            _warehouseRepository.Update(warehouse);
            return warehouse;
        }

        public bool DeactivateWarehouse(int warehouseId)
        {
            var warehouse = _warehouseRepository.GetById(warehouseId);
            if (warehouse == null)
            {
                return false;
            }

            warehouse.IsActive = false;
            _warehouseRepository.Update(warehouse);
            return true;
        }

        public IEnumerable<Warehouse> GetActiveWarehouses()
        {
            return _warehouseRepository.GetActiveWarehouses();
        }
    }
}
