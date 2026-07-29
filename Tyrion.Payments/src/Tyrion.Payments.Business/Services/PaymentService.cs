using System;
using System.Collections.Generic;
using Tyrion.Payments.Business.Interfaces;
using Tyrion.Payments.Business.Models;
using Tyrion.Payments.Data.Entities;
using Tyrion.Payments.Data.Interfaces;

namespace Tyrion.Payments.Business.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IRefundRepository _refundRepository;

        public PaymentService(IPaymentRepository paymentRepository, IRefundRepository refundRepository)
        {
            _paymentRepository = paymentRepository ?? throw new ArgumentNullException(nameof(paymentRepository));
            _refundRepository = refundRepository ?? throw new ArgumentNullException(nameof(refundRepository));
        }

        public Payment AuthorizePayment(PaymentRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var payment = new Payment
            {
                OrderId = request.OrderId,
                Amount = request.Amount,
                Currency = request.Currency,
                PaymentMethod = request.PaymentMethodId.ToString(),
                Status = "Authorized",
                TransactionId = Guid.NewGuid().ToString("N"),
                ProcessedDate = DateTime.UtcNow
            };

            _paymentRepository.Add(payment);
            return payment;
        }

        public Payment CapturePayment(int paymentId)
        {
            var payment = _paymentRepository.GetById(paymentId);
            if (payment == null)
                throw new InvalidOperationException($"Payment with ID {paymentId} not found.");

            if (payment.Status != "Authorized")
                throw new InvalidOperationException($"Payment must be in 'Authorized' status to capture. Current status: {payment.Status}");

            payment.Status = "Captured";
            payment.ProcessedDate = DateTime.UtcNow;
            _paymentRepository.Update(payment);

            return payment;
        }

        public Refund RefundPayment(RefundRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var payment = _paymentRepository.GetById(request.PaymentId);
            if (payment == null)
                throw new InvalidOperationException($"Payment with ID {request.PaymentId} not found.");

            if (payment.Status != "Captured")
                throw new InvalidOperationException($"Payment must be in 'Captured' status to refund. Current status: {payment.Status}");

            var refund = new Refund
            {
                PaymentId = request.PaymentId,
                Amount = request.Amount,
                Reason = request.Reason,
                Status = "Pending"
            };

            _refundRepository.Add(refund);

            payment.Status = "Refunded";
            _paymentRepository.Update(payment);

            return refund;
        }

        public IEnumerable<Payment> GetPaymentsByOrder(int orderId)
        {
            return _paymentRepository.GetByOrder(orderId);
        }

        public string GetPaymentStatus(int paymentId)
        {
            var payment = _paymentRepository.GetById(paymentId);
            if (payment == null)
                throw new InvalidOperationException($"Payment with ID {paymentId} not found.");

            return payment.Status;
        }
    }
}
