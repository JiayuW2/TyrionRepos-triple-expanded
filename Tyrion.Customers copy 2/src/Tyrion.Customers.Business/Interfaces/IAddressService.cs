using System.Collections.Generic;
using Tyrion.Customers.Data.Entities;

namespace Tyrion.Customers.Business.Interfaces
{
    public interface IAddressService
    {
        Address AddAddress(Address address);

        Address UpdateAddress(Address address);

        void RemoveAddress(int addressId);

        IEnumerable<Address> GetCustomerAddresses(int customerId);

        void SetDefaultAddress(int customerId, int addressId);
    }
}
