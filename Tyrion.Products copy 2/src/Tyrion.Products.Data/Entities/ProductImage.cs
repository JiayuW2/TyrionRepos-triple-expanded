using Tyrion.Core.Data.Entities;

namespace Tyrion.Products.Data.Entities
{
    public class ProductImage : BaseEntity
    {
        public int ProductId { get; set; }

        public string Url { get; set; }

        public string AltText { get; set; }

        public int SortOrder { get; set; }

        public bool IsPrimary { get; set; }
    }
}
