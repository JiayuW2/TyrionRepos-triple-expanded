namespace Tyrion.Products.Business.Models
{
    public class ProductSearchCriteria
    {
        public string NameQuery { get; set; }

        public int? CategoryId { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public bool? IsActive { get; set; }
    }
}
