using System.Collections.Generic;
using Tyrion.Customers.Business.Models;
using Tyrion.Customers.Data.Entities;

namespace Tyrion.Customers.Business.Interfaces
{
    public interface ICustomerService
    {
        Customer RegisterCustomer(CustomerRegistrationModel model);

        Customer UpdateProfile(Customer customer);

        void DeactivateCustomer(int customerId);

        Customer GetByEmail(string email);

        IEnumerable<Customer> SearchCustomers(CustomerSearchCriteria criteria);
    }
}
