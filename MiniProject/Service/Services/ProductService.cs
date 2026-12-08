using Domain.Models;
using Repository.Repositories.IRepositories;
using Repository.Repositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services.IServices;

namespace Service.Services
{
    public class ProductService : IProductsService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        public ProductService()
        {
            _categoryRepository = new CategoryRepository();
            _productRepository = new ProductRepository();
        }

        public void CreateProduct(Product product, int? categoryId)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), Messages.NullProduct);
            }

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                throw new ValidationException(Messages.EmptyProductName);
            }

            string name = product.Name.Trim();

            bool isExist = _productRepository.GetAll().Any(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));

            if (isExist)
            {
                throw new AlreadyExsistException(string.Format(Messages.ProductAlreadyExists, name));
            }

            if (product.Count < 0)
            {
                throw new ValidationException(Messages.NegativeProductCount);
            }

            if (product.Price < 0)
            {
                throw new ValidationException(Messages.NegativeProductPrice);
            }

            if (categoryId == null)
            {
                throw new ArgumentNullException(nameof(categoryId), Messages.NullCategoryId);
            }

            if (categoryId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(categoryId), Messages.NonPositiveCategoryId);
            }

            var category = _categoryRepository.GetById(categoryId.Value);

            if (category == null)
            {
                throw new NotFoundException(string.Format(Messages.CategoryNotFound, categoryId));
            }

            product.Name = name;
            product.Category = category;

            _productRepository.Create(product);
        }

        public void DeleteProductById(int? productId)
        {
            var data = GetProductById(productId);

            _productRepository.Delete(data);
        }

        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                throw new ValidationException(Messages.EmptyCategoryName);
            }

            categoryName = categoryName.Trim();

            bool categoryExists = _categoryRepository.GetAll().Any(c => string.Equals(c.Name, categoryName, StringComparison.OrdinalIgnoreCase));

            if (!categoryExists)
            {
                throw new NotFoundException(string.Format(Messages.CategoryNameNotFound, categoryName));
            }

            var products = GetAllProducts();

            var result = products.Where(p => p.Category != null && string.Equals(p.Category.Name, categoryName, StringComparison.OrdinalIgnoreCase)).ToList();

            if (result.Count == 0)
            {
                throw new NotFoundException(string.Format(Messages.CategoryHasNoProducts, categoryName));
            }

            return result;
        }

        public List<Product> GetAllProducts()
        {
            var products = _productRepository.GetAll();

            if (products == null || products.Count == 0)
            {
                throw new EmptyListException(Messages.EmptyProductList);
            }

            return products;
        }

        public Product GetProductById(int? productId)
        {
            if (productId == null)
            {
                throw new ArgumentNullException(nameof(productId), Messages.NullProductId);
            }

            if (productId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(productId), Messages.NonPositiveProductId);
            }

            var data = _productRepository.GetById(productId.Value);

            if (data == null)
            {
                throw new NotFoundException(string.Format(Messages.ProductNotFound, productId));
            }

            return data;
        }

        public List<Product> SearchProductsByName(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
            {
                throw new ValidationException(Messages.EmptySearchText);
            }

            productName = productName.Trim();

            var products = GetAllProducts();

            var result = products.Where(p => p.Name.Contains(productName, StringComparison.OrdinalIgnoreCase)).ToList();

            if (result.Count == 0)
            {
                throw new NotFoundException(string.Format(Messages.ProductSearchNotFound, productName));
            }

            return result;
        }

        public List<Product> SortProductsByPrice()
        {
            var products = GetAllProducts();

            return products.OrderBy(p => p.Price).ToList();
        }

        public void UpdateProduct(int? productId, Product product, int? categoryId)
        {
            var data = GetProductById(productId);

            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), Messages.NullProduct);
            }

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                throw new ValidationException(Messages.EmptyProductName);
            }

            string newName = product.Name.Trim();

            bool isExist = _productRepository.GetAll().Any(p => p.Id != data.Id && string.Equals(p.Name, newName, StringComparison.OrdinalIgnoreCase));

            if (isExist)
            {
                throw new AlreadyExsistException(string.Format(Messages.ProductAlreadyExists, newName));
            }

            if (product.Count < 0)
            {
                throw new ValidationException(Messages.NegativeProductCount);
            }

            if (product.Price < 0)
            {
                throw new ValidationException(Messages.NegativeProductPrice);
            }

            if (categoryId == null)
            {
                throw new ArgumentNullException(nameof(categoryId), Messages.NullCategoryId);
            }

            if (categoryId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(categoryId), Messages.NonPositiveCategoryId);
            }

            var category = _categoryRepository.GetById(categoryId.Value);

            if (category == null)
            {
                throw new NotFoundException(string.Format(Messages.CategoryNotFound, categoryId));
            }

            data.Name = newName;
            data.Count = product.Count;
            data.Price = product.Price;
            data.Category = category;

            _productRepository.Update(data);
        }
    }
}