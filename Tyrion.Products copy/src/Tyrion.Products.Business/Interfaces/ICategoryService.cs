using System.Collections.Generic;
using Tyrion.Products.Data.Entities;

namespace Tyrion.Products.Business.Interfaces
{
    public interface ICategoryService
    {
        Category CreateCategory(Category category);

        Category UpdateCategory(Category category);

        IEnumerable<Category> GetCategoryTree(int? parentCategoryId = null);

        IEnumerable<Category> GetRootCategories();
    }
}
