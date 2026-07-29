using System.Collections.Generic;
using Tyrion.Products.Business.Models;
using Tyrion.Products.Data.Entities;

namespace Tyrion.Products.Business.Interfaces
{
    public interface IProductService
    {
        Product CreateProduct(ProductCreateModel model);

        Product UpdateProduct(Product product);

        void DeactivateProduct(int productId);

        Product GetBySku(string sku);

        IEnumerable<Product> SearchProducts(ProductSearchCriteria criteria);

        IEnumerable<Product> GetByCategory(int categoryId);
    }
}
