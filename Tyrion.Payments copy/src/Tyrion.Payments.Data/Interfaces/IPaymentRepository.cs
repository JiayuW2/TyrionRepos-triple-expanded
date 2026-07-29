using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Payments.Data.Entities;

namespace Tyrion.Payments.Data.Interfaces
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        IEnumerable<Payment> GetByOrder(int orderId);

        Payment GetByTransactionId(string transactionId);

        IEnumerable<Payment> GetByStatus(string status);
    }
}
