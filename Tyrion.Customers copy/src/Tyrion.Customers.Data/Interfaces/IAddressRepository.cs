using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Customers.Data.Entities;

namespace Tyrion.Customers.Data.Interfaces
{
    public interface IAddressRepository : IRepository<Address>
    {
        IEnumerable<Address> GetByCustomerId(int customerId);
    }
}
