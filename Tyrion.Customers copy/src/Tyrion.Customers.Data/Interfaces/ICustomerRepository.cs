using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Customers.Data.Entities;

namespace Tyrion.Customers.Data.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Customer GetByEmail(string email);

        IEnumerable<Customer> GetActiveCustomers();

        IEnumerable<Customer> SearchByName(string name);
    }
}
