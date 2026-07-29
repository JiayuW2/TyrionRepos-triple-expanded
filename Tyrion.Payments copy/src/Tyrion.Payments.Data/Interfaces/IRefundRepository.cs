using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Payments.Data.Entities;

namespace Tyrion.Payments.Data.Interfaces
{
    public interface IRefundRepository : IRepository<Refund>
    {
        IEnumerable<Refund> GetByPayment(int paymentId);

        IEnumerable<Refund> GetPendingRefunds();
    }
}
