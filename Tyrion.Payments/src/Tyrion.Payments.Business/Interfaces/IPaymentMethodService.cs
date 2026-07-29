using System.Collections.Generic;
using Tyrion.Payments.Data.Entities;

namespace Tyrion.Payments.Business.Interfaces
{
    public interface IPaymentMethodService
    {
        PaymentMethod AddPaymentMethod(PaymentMethod paymentMethod);

        void RemovePaymentMethod(int paymentMethodId);

        IEnumerable<PaymentMethod> GetCustomerPaymentMethods(int customerId);

        void SetDefault(int customerId, int paymentMethodId);
    }
}
