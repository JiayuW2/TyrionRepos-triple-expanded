using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Products.Data.Entities;

namespace Tyrion.Products.Data.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Product GetBySku(string sku);

        IEnumerable<Product> GetByCategory(int categoryId);

        IEnumerable<Product> SearchProducts(string searchTerm);

        IEnumerable<Product> GetActiveProducts();
    }
}
