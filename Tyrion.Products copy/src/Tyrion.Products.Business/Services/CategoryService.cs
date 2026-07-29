using System;
using System.Collections.Generic;
using Tyrion.Products.Business.Interfaces;
using Tyrion.Products.Data.Entities;
using Tyrion.Products.Data.Interfaces;

namespace Tyrion.Products.Business.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
        }

        public Category CreateCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            _categoryRepository.Add(category);
            return category;
        }

        public Category UpdateCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            _categoryRepository.Update(category);
            return category;
        }

        public IEnumerable<Category> GetCategoryTree(int? parentCategoryId = null)
        {
            if (parentCategoryId.HasValue)
                return _categoryRepository.GetSubCategories(parentCategoryId.Value);

            return _categoryRepository.GetRootCategories();
        }

        public IEnumerable<Category> GetRootCategories()
        {
            return _categoryRepository.GetRootCategories();
        }
    }
}
