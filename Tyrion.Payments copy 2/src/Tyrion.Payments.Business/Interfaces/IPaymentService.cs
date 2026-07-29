using System.Collections.Generic;
using Tyrion.Payments.Data.Entities;
using Tyrion.Payments.Business.Models;

namespace Tyrion.Payments.Business.Interfaces
{
    public interface IPaymentService
    {
        Payment AuthorizePayment(PaymentRequest request);

        Payment CapturePayment(int paymentId);

        Refund RefundPayment(RefundRequest request);

        IEnumerable<Payment> GetPaymentsByOrder(int orderId);

        string GetPaymentStatus(int paymentId);
    }
}
