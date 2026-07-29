using System;
using System.Collections.Generic;
using System.Linq;
using Tyrion.Payments.Business.Interfaces;
using Tyrion.Payments.Data.Entities;
using Tyrion.Core.Data.Interfaces;

namespace Tyrion.Payments.Business.Services
{
    public class PaymentMethodService : IPaymentMethodService
    {
        private readonly IRepository<PaymentMethod> _paymentMethodRepository;

        public PaymentMethodService(IRepository<PaymentMethod> paymentMethodRepository)
        {
            _paymentMethodRepository = paymentMethodRepository ?? throw new ArgumentNullException(nameof(paymentMethodRepository));
        }

        public PaymentMethod AddPaymentMethod(PaymentMethod paymentMethod)
        {
            if (paymentMethod == null)
                throw new ArgumentNullException(nameof(paymentMethod));

            _paymentMethodRepository.Add(paymentMethod);
            return paymentMethod;
        }

        public void RemovePaymentMethod(int paymentMethodId)
        {
            var method = _paymentMethodRepository.GetById(paymentMethodId);
            if (method == null)
                throw new InvalidOperationException($"Payment method with ID {paymentMethodId} not found.");

            _paymentMethodRepository.Delete(method);
        }

        public IEnumerable<PaymentMethod> GetCustomerPaymentMethods(int customerId)
        {
            return _paymentMethodRepository.GetAll().Where(m => m.CustomerId == customerId);
        }

        public void SetDefault(int customerId, int paymentMethodId)
        {
            var methods = _paymentMethodRepository.GetAll().Where(m => m.CustomerId == customerId).ToList();

            foreach (var method in methods)
            {
                method.IsDefault = method.Id == paymentMethodId;
                _paymentMethodRepository.Update(method);
            }
        }
    }
}
