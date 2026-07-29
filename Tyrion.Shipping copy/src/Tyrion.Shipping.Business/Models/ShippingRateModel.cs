namespace Tyrion.Shipping.Business.Models
{
    public class ShippingRateModel
    {
        public string Carrier { get; set; }

        public decimal Cost { get; set; }

        public int EstimatedDays { get; set; }

        public string ServiceLevel { get; set; }
    }
}
