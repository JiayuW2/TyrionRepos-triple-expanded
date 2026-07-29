using System;
using System.Collections.Generic;
using System.Linq;
using Tyrion.Products.Business.Interfaces;
using Tyrion.Products.Business.Models;
using Tyrion.Products.Data.Entities;
using Tyrion.Products.Data.Interfaces;

namespace Tyrion.Products.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        }

        public Product CreateProduct(ProductCreateModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var existingProduct = _productRepository.GetBySku(model.Sku);
            if (existingProduct != null)
                throw new InvalidOperationException($"A product with SKU '{model.Sku}' already exists.");

            var product = new Product
            {
                Name = model.Name,
                Description = model.Description,
                Sku = model.Sku,
                Price = model.Price,
                Cost = model.Cost,
                CategoryId = model.CategoryId,
                IsActive = true
            };

            _productRepository.Add(product);
            return product;
        }

        public Product UpdateProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            _productRepository.Update(product);
            return product;
        }

        public void DeactivateProduct(int productId)
        {
            var product = _productRepository.GetById(productId);
            if (product == null)
                throw new InvalidOperationException($"Product with ID {productId} not found.");

            product.IsActive = false;
            _productRepository.Update(product);
        }

        public Product GetBySku(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("SKU cannot be null or empty.", nameof(sku));

            return _productRepository.GetBySku(sku);
        }

        public IEnumerable<Product> SearchProducts(ProductSearchCriteria criteria)
        {
            if (criteria == null)
                throw new ArgumentNullException(nameof(criteria));

            var products = string.IsNullOrWhiteSpace(criteria.NameQuery)
                ? _productRepository.GetAll()
                : _productRepository.SearchProducts(criteria.NameQuery);

            if (criteria.CategoryId.HasValue)
                products = products.Where(p => p.CategoryId == criteria.CategoryId.Value);

            if (criteria.MinPrice.HasValue)
                products = products.Where(p => p.Price >= criteria.MinPrice.Value);

            if (criteria.MaxPrice.HasValue)
                products = products.Where(p => p.Price <= criteria.MaxPrice.Value);

            if (criteria.IsActive.HasValue)
                products = products.Where(p => p.IsActive == criteria.IsActive.Value);

            return products;
        }

        public IEnumerable<Product> GetByCategory(int categoryId)
        {
            return _productRepository.GetByCategory(categoryId);
        }
    }
}
