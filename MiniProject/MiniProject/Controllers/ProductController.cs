using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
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

                "Available Categories:".WriteInfo();

                foreach (var category in categories)
                {
                    $"ID: {category.Id}, Name: {category.Name}".WriteInfo();
                }

                "Please enter Product name:".WriteInput();
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ValidationException(Messages.EmptyProductName);
                }

                "Please enter Product count:".WriteInput();
                string? countInput = Console.ReadLine();

                if (!int.TryParse(countInput, out int count))
                {
                    throw new ValidationException(Messages.InvalidProductCount);
                }

                if (count < 0)
                {
                    throw new ValidationException(Messages.NegativeProductCount);
                }

                "Please enter Product price:".WriteInput();
                string? priceInput = Console.ReadLine();

                if (!decimal.TryParse(priceInput, out decimal price))
                {
                    throw new ValidationException(Messages.InvalidProductPrice);
                }

                if (price < 0)
                {
                    throw new ValidationException(Messages.NegativeProductPrice);
                }

                "Please enter Category ID:".WriteInput();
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

                "Product created successfully.".WriteSuccess();
            }
            catch (EmptyListException ex)
            {
                ex.Message.WriteError();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteError();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception ex)
            {
                ex.Message.WriteError();
            }
        }

        public void UpdateProduct()
        {
            try
            {
                "Please enter Product ID to update:".WriteInput();
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ValidationException(Messages.EmptyProductId);
                }

                if (!int.TryParse(input, out int id))
                {
                    throw new ValidationException(Messages.InvalidProductId);
                }

                var data = _productService.GetProductById(id);

                "Current Product information:".WriteInfo();
                $"ID: {data.Id}".WriteInfo();
                $"Name: {data.Name}".WriteInfo();
                $"Count: {data.Count}".WriteInfo();
                $"Price: {data.Price}".WriteInfo();
                $"Category: {data.Category.Name}".WriteInfo();

                "Please enter new Product name or press Enter to keep the current name:".WriteInput();
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    name = data.Name;
                }
                else
                {
                    name = name.Trim();
                }

                "Please enter new Product count or press Enter to keep the current count:".WriteInput();
                string? countInput = Console.ReadLine();

                int count = data.Count;

                if (!string.IsNullOrWhiteSpace(countInput))
                {
                    if (!int.TryParse(countInput, out count))
                    {
                        throw new ValidationException(Messages.InvalidProductCount);
                    }

                    if (count < 0)
                    {
                        throw new ValidationException(Messages.NegativeProductCount);
                    }
                }

                "Please enter new Product price or press Enter to keep the current price:".WriteInput();
                string? priceInput = Console.ReadLine();

                decimal price = data.Price;

                if (!string.IsNullOrWhiteSpace(priceInput))
                {
                    if (!decimal.TryParse(priceInput, out price))
                    {
                        throw new ValidationException(Messages.InvalidProductPrice);
                    }

                    if (price < 0)
                    {
                        throw new ValidationException(Messages.NegativeProductPrice);
                    }
                }

                var categories = _categoryService.GetAllCategories();

                "Available Categories:".WriteInfo();

                foreach (var category in categories)
                {
                    $"ID: {category.Id}, Name: {category.Name}".WriteInfo();
                }

                "Please enter new Category ID or press Enter to keep the current category:".WriteInput();
                string? categoryInput = Console.ReadLine();

                int categoryId = data.Category.Id;

                if (!string.IsNullOrWhiteSpace(categoryInput))
                {
                    if (!int.TryParse(categoryInput, out categoryId))
                    {
                        throw new ValidationException(Messages.InvalidCategoryId);
                    }
                }

                if (string.Equals(name, data.Name, StringComparison.OrdinalIgnoreCase) && count == data.Count && price == data.Price && categoryId == data.Category.Id)
                {
                    Messages.NoChangesMade.WriteWarning();
                    GetAllProducts();
                    return;
                }

                _productService.UpdateProduct(id, new Product
                {
                    Name = name,
                    Count = count,
                    Price = price
                }, categoryId);

                "Product updated successfully.".WriteSuccess();

                GetAllProducts();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteError();
            }
            catch (AlreadyExsistException ex)
            {
                ex.Message.WriteError();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (EmptyListException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception ex)
            {
                ex.Message.WriteError();
            }
        }

        public void DeleteProductById()
        {
            try
            {
                "Please enter Product ID to delete:".WriteInput();
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ValidationException(Messages.EmptyProductId);
                }

                if (!int.TryParse(input, out int id))
                {
                    throw new ValidationException(Messages.InvalidProductId);
                }

                var data = _productService.GetProductById(id);

                $"Are you sure you want to delete '{data.Name}'? (Y/N)".WriteWarning();

                string? answer = Console.ReadLine()?.Trim();

                if (string.Equals(answer, "Y", StringComparison.OrdinalIgnoreCase))
                {
                    _productService.DeleteProductById(id);

                    "Product deleted successfully.".WriteSuccess();
                }
                else if (string.Equals(answer, "N", StringComparison.OrdinalIgnoreCase))
                {
                    Messages.DeleteCancelled.WriteWarning();
                }
                else
                {
                    throw new ValidationException(Messages.InvalidConfirmation);
                }
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteError();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception ex)
            {
                ex.Message.WriteError();
            }
        }

        public void GetProductById()
        {
            try
            {
                "Please enter Product ID:".WriteInput();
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

                $"ID: {product.Id}".WriteInfo();
                $"Name: {product.Name}".WriteInfo();
                $"Count: {product.Count}".WriteInfo();
                $"Price: {product.Price}".WriteInfo();
                $"Category: {product.Category.Name}".WriteInfo();
                $"Created Date: {product.CreatedDate}".WriteInfo();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteError();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception ex)
            {
                ex.Message.WriteError();
            }
        }

        public void SearchProductsByName()
        {
            try
            {
                "Please enter Product name to search:".WriteInput();
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ValidationException(Messages.EmptySearchText);
                }

                var result = _productService.SearchProductsByName(name);

                "Search results:".WriteInfo();

                foreach (var product in result)
                {
                    $"ID: {product.Id}, Name: {product.Name}, Count: {product.Count}, Price: {product.Price}, Category: {product.Category.Name}, Created Date: {product.CreatedDate}".WriteInfo();
                }
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (EmptyListException ex)
            {
                ex.Message.WriteError();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception ex)
            {
                ex.Message.WriteError();
            }
        }

        public void FilterProductsByCategoryName()
        {
            try
            {
                "Please enter Category name:".WriteInput();
                string? categoryName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(categoryName))
                {
                    throw new ValidationException(Messages.EmptyCategoryName);
                }

                var result = _productService.FilterProductsByCategoryName(categoryName);

                "Filtered Products:".WriteInfo();

                foreach (var product in result)
                {
                    $"ID: {product.Id}, Name: {product.Name}, Count: {product.Count}, Price: {product.Price}, Category: {product.Category.Name}, Created Date: {product.CreatedDate}".WriteInfo();
                }
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (NotFoundException ex)
            {
                ex.Message.WriteError();
            }
            catch (EmptyListException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception ex)
            {
                ex.Message.WriteError();
            }
        }

        public void SortProductsByPrice()
        {
            try
            {
                var result = _productService.SortProductsByPrice();

                "Products sorted by price (Low to High):".WriteInfo();

                foreach (var product in result)
                {
                    $"ID: {product.Id}, Name: {product.Name}, Count: {product.Count}, Price: {product.Price}, Category: {product.Category.Name}, Created Date: {product.CreatedDate}".WriteInfo();
                }
            }
            catch (EmptyListException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception ex)
            {
                ex.Message.WriteError();
            }
        }

        public void GetAllProducts()
        {
            try
            {
                var result = _productService.GetAllProducts();

                "All Products:".WriteInfo();

                foreach (var product in result)
                {
                    $"ID: {product.Id}, Name: {product.Name}, Count: {product.Count}, Price: {product.Price}, Category: {product.Category.Name}, Created Date: {product.CreatedDate}".WriteInfo();
                }
            }
            catch (EmptyListException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception ex)
            {
                ex.Message.WriteError();
            }
        }
    }
}