using System;
using Tyrion.Core.Data.Entities;

namespace Tyrion.Payments.Data.Entities
{
    public class Refund : BaseEntity
    {
        public int PaymentId { get; set; }

        public decimal Amount { get; set; }

        public string Reason { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime? ProcessedDate { get; set; }
    }
}
