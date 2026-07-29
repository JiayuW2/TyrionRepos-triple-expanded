using System;
using Tyrion.Core.Data.Entities;

namespace Tyrion.Payments.Data.Entities
{
    public class PaymentMethod : BaseEntity
    {
        public int CustomerId { get; set; }

        public string Type { get; set; }

        public string Last4Digits { get; set; }

        public int ExpiryMonth { get; set; }

        public int ExpiryYear { get; set; }

        public bool IsDefault { get; set; }

        public string Token { get; set; }
    }
}
