using System;
using System.Collections.Generic;
using System.Linq;
using Tyrion.Customers.Business.Interfaces;
using Tyrion.Customers.Business.Models;
using Tyrion.Customers.Data.Entities;
using Tyrion.Customers.Data.Interfaces;

namespace Tyrion.Customers.Business.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
        }

        public Customer RegisterCustomer(CustomerRegistrationModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var existingCustomer = _customerRepository.GetByEmail(model.Email);
            if (existingCustomer != null)
                throw new InvalidOperationException($"A customer with email '{model.Email}' already exists.");

            var customer = new Customer
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Phone = model.Phone,
                IsActive = true
            };

            _customerRepository.Add(customer);
            return customer;
        }

        public Customer UpdateProfile(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            _customerRepository.Update(customer);
            return customer;
        }

        public void DeactivateCustomer(int customerId)
        {
            var customer = _customerRepository.GetById(customerId);
            if (customer == null)
                throw new InvalidOperationException($"Customer with ID {customerId} not found.");

            customer.IsActive = false;
            _customerRepository.Update(customer);
        }

        public Customer GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));

            return _customerRepository.GetByEmail(email);
        }

        public IEnumerable<Customer> SearchCustomers(CustomerSearchCriteria criteria)
        {
            if (criteria == null)
                throw new ArgumentNullException(nameof(criteria));

            IEnumerable<Customer> results;

            if (!string.IsNullOrWhiteSpace(criteria.Email))
            {
                var customer = _customerRepository.GetByEmail(criteria.Email);
                results = customer != null ? new[] { customer } : Enumerable.Empty<Customer>();
            }
            else if (!string.IsNullOrWhiteSpace(criteria.NameQuery))
            {
                results = _customerRepository.SearchByName(criteria.NameQuery);
            }
            else
            {
                results = _customerRepository.GetActiveCustomers();
            }

            if (criteria.IsActive.HasValue)
            {
                results = results.Where(c => c.IsActive == criteria.IsActive.Value);
            }

            return results;
        }
    }
}
