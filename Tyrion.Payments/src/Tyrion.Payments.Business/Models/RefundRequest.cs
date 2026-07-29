namespace Tyrion.Payments.Business.Models
{
    public class RefundRequest
    {
        public int PaymentId { get; set; }

        public decimal Amount { get; set; }

        public string Reason { get; set; }
    }
}
