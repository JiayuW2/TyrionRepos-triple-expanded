namespace Tyrion.Payments.Business.Models
{
    public class PaymentRequest
    {
        public int OrderId { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; } = "USD";

        public int PaymentMethodId { get; set; }
    }
}
