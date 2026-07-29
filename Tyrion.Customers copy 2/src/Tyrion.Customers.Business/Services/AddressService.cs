using System;
using System.Collections.Generic;
using System.Linq;
using Tyrion.Customers.Business.Interfaces;
using Tyrion.Customers.Data.Entities;
using Tyrion.Customers.Data.Interfaces;

namespace Tyrion.Customers.Business.Services
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _addressRepository;

        public AddressService(IAddressRepository addressRepository)
        {
            _addressRepository = addressRepository ?? throw new ArgumentNullException(nameof(addressRepository));
        }

        public Address AddAddress(Address address)
        {
            if (address == null)
                throw new ArgumentNullException(nameof(address));

            _addressRepository.Add(address);
            return address;
        }

        public Address UpdateAddress(Address address)
        {
            if (address == null)
                throw new ArgumentNullException(nameof(address));

            _addressRepository.Update(address);
            return address;
        }

        public void RemoveAddress(int addressId)
        {
            var address = _addressRepository.GetById(addressId);
            if (address == null)
                throw new InvalidOperationException($"Address with ID {addressId} not found.");

            _addressRepository.Delete(address);
        }

        public IEnumerable<Address> GetCustomerAddresses(int customerId)
        {
            return _addressRepository.GetByCustomerId(customerId);
        }

        public void SetDefaultAddress(int customerId, int addressId)
        {
            var addresses = _addressRepository.GetByCustomerId(customerId).ToList();

            foreach (var address in addresses)
            {
                address.IsDefault = (address.Id == addressId);
                _addressRepository.Update(address);
            }
        }
    }
}
