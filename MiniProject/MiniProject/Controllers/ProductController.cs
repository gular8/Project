using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services;
using Service.Services.IServices;

namespace MiniProject.Controllers
{
    internal class ProductController
    {
        private readonly IProductsService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController()
        {
            _productService = new ProductService();
            _categoryService = new CategoryService();
        }

        // Methods

        public void CreateProduct()
        {
            try
            {
                var categories = _categoryService.GetAllCategories();

                Console.WriteLine("Available Categories:");

                foreach (var category in categories)
                {
                    Console.WriteLine($"ID: {category.Id}, Name: {category.Name}");
                }

                Console.WriteLine("Please enter Product name:");
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ValidationException(Messages.EmptyProductName);
                }

                Console.WriteLine("Please enter Product count:");
                string? countInput = Console.ReadLine();

                if (!int.TryParse(countInput, out int count))
                {
                    throw new ValidationException(Messages.InvalidProductCount);
                }

                if (count < 0)
                {
                    throw new ValidationException(Messages.NegativeProductCount);
                }

                Console.WriteLine("Please enter Product price:");
                string? priceInput = Console.ReadLine();

                if (!decimal.TryParse(priceInput, out decimal price))
                {
                    throw new ValidationException(Messages.InvalidProductPrice);
                }

                if (price < 0)
                {
                    throw new ValidationException(Messages.NegativeProductPrice);
                }

                Console.WriteLine("Please enter Category ID:");
                string? categoryInput = Console.ReadLine();

                if (!int.TryParse(categoryInput, out int categoryId))
                {
                    throw new ValidationException(Messages.InvalidCategoryId);
                }

                _productService.CreateProduct(new Product
                {
                    Name = name,
                    Count = count,
                    Price = price
                }, categoryId);

                Console.WriteLine("Product created successfully.");
            }
            catch (EmptyListException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ValidationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void UpdateProduct()
        {
            try
            {
                Console.WriteLine("Please enter Product ID to update:");
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int id))
                {
                    throw new ValidationException(Messages.InvalidProductId);
                }

                var data = _productService.GetProductById(id);

                Console.WriteLine("Current Product information:");
                Console.WriteLine($"ID: {data.Id}");
                Console.WriteLine($"Name: {data.Name}");
                Console.WriteLine($"Count: {data.Count}");
                Console.WriteLine($"Price: {data.Price}");
                Console.WriteLine($"Category: {data.Category.Name}");

                Console.WriteLine("Please enter new Product name:");
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ValidationException(Messages.EmptyProductName);
                }

                Console.WriteLine("Please enter new Product count:");
                string? countInput = Console.ReadLine();

                if (!int.TryParse(countInput, out int count))
                {
                    throw new ValidationException(Messages.InvalidProductCount);
                }

                if (count < 0)
                {
                    throw new ValidationException(Messages.NegativeProductCount);
                }

                Console.WriteLine("Please enter new Product price:");
                string? priceInput = Console.ReadLine();

                if (!decimal.TryParse(priceInput, out decimal price))
                {
                    throw new ValidationException(Messages.InvalidProductPrice);
                }

                if (price < 0)
                {
                    throw new ValidationException(Messages.NegativeProductPrice);
                }

                var categories = _categoryService.GetAllCategories();

                Console.WriteLine("Available Categories:");

                foreach (var category in categories)
                {
                    Console.WriteLine($"ID: {category.Id}, Name: {category.Name}");
                }

                Console.WriteLine("Please enter new Category ID:");
                string? categoryInput = Console.ReadLine();

                if (!int.TryParse(categoryInput, out int categoryId))
                {
                    throw new ValidationException(Messages.InvalidCategoryId);
                }

                _productService.UpdateProduct(id, new Product
                {
                    Name = name,
                    Count = count,
                    Price = price
                }, categoryId);

                Console.WriteLine("Product updated successfully.");
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ValidationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (EmptyListException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void DeleteProductById()
        {
            try
            {
                Console.WriteLine("Please enter Product ID to delete:");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ValidationException(Messages.EmptyProductId);
                }

                if (!int.TryParse(input, out int id))
                {
                    throw new ValidationException(Messages.InvalidProductId);
                }

                _productService.DeleteProductById(id);

                Console.WriteLine("Product deleted successfully.");
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ValidationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetProductById()
        {
            try
            {
                Console.WriteLine("Please enter Product ID:");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ValidationException(Messages.EmptyProductId);
                }

                if (!int.TryParse(input, out int id))
                {
                    throw new ValidationException(Messages.InvalidProductId);
                }

                var product = _productService.GetProductById(id);

                Console.WriteLine($"ID: {product.Id}");
                Console.WriteLine($"Name: {product.Name}");
                Console.WriteLine($"Count: {product.Count}");
                Console.WriteLine($"Price: {product.Price}");
                Console.WriteLine($"Category: {product.Category.Name}");
                Console.WriteLine($"Created Date: {product.CreatedDate}");
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ValidationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void SearchProductsByName()
        {
            try
            {
                Console.WriteLine("Please enter Product name to search:");
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ValidationException(Messages.EmptySearchText);
                }

                var result = _productService.SearchProductsByName(name);

                Console.WriteLine("Search results:");

                foreach (var product in result)
                {
                    Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Count: {product.Count}, Price: {product.Price}, Category: {product.Category.Name}, Created Date: {product.CreatedDate}");
                }
            }
            catch (ValidationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (EmptyListException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void FilterProductsByCategoryName()
        {
            try
            {
                Console.WriteLine("Please enter Category name:");
                string? categoryName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(categoryName))
                {
                    throw new ValidationException(Messages.EmptyCategoryName);
                }

                var result = _productService.FilterProductsByCategoryName(categoryName);

                Console.WriteLine("Filtered Products:");

                foreach (var product in result)
                {
                    Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Count: {product.Count}, Price: {product.Price}, Category: {product.Category.Name}, Created Date: {product.CreatedDate}");
                }
            }
            catch (ValidationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (EmptyListException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void SortProductsByPrice()
        {
            try
            {
                var result = _productService.SortProductsByPrice();

                Console.WriteLine("Products sorted by price (Low to High):");

                foreach (var product in result)
                {
                    Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Count: {product.Count}, Price: {product.Price}, Category: {product.Category.Name}, Created Date: {product.CreatedDate}");
                }
            }
            catch (EmptyListException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetAllProducts()
        {
            try
            {
                var result = _productService.GetAllProducts();

                Console.WriteLine("All Products:");

                foreach (var product in result)
                {
                    Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Count: {product.Count}, Price: {product.Price}, Category: {product.Category.Name}, Created Date: {product.CreatedDate}");
                }
            }
            catch (EmptyListException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}