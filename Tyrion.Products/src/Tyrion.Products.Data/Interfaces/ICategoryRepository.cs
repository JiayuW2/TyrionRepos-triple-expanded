using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Products.Data.Entities;

namespace Tyrion.Products.Data.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        IEnumerable<Category> GetRootCategories();

        IEnumerable<Category> GetSubCategories(int parentCategoryId);
    }
}
