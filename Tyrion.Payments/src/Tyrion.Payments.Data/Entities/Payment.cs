using System;
using Tyrion.Core.Data.Entities;

namespace Tyrion.Payments.Data.Entities
{
    public class Payment : BaseEntity
    {
        public int OrderId { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; } = "USD";

        public string PaymentMethod { get; set; }

        public string Status { get; set; } = "Pending";

        public string TransactionId { get; set; }

        public DateTime? ProcessedDate { get; set; }
    }
}
