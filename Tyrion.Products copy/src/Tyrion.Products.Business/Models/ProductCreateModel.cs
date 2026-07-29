namespace Tyrion.Products.Business.Models
{
    public class ProductCreateModel
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Sku { get; set; }

        public decimal Price { get; set; }

        public decimal Cost { get; set; }

        public int CategoryId { get; set; }
    }
}
