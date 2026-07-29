using Tyrion.Core.Data.Entities;

namespace Tyrion.Products.Data.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Sku { get; set; }

        public decimal Price { get; set; }

        public decimal Cost { get; set; }

        public bool IsActive { get; set; }

        public int CategoryId { get; set; }
    }
}
