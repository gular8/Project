using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services;
using Service.Services.IServices;

namespace MiniProject.Controllers
{
    internal class CategoryController
    {
        private readonly ICategoryService _categoryService;

        public CategoryController()
        {
            _categoryService = new CategoryService();
        }

        // 1. Create Category
        public void CreateCategory()
        {
            try
            {
                Console.WriteLine("Please enter Category name:");
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ValidationException(Messages.EmptyCategoryName);
                }

                _categoryService.CreateCategory(new Category { Name = name });

                Console.WriteLine("Category created successfully.");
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

        // 2. Delete Category
        public void DeleteCategory()
        {
            try
            {
                Console.WriteLine("Please enter Category ID to delete:");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ValidationException(Messages.EmptyCategoryId);
                }

                if (!int.TryParse(input, out int id))
                {
                    throw new ValidationException(Messages.InvalidCategoryId);
                }

                _categoryService.DeleteCategory(id);

                Console.WriteLine("Category deleted successfully.");
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (CategoryHasProductException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // 3. Get All Categories
        public void GetAllCategories()
        {
            try
            {
                var result = _categoryService.GetAllCategories();

                foreach (var category in result)
                {
                    Console.WriteLine($"ID: {category.Id}, Name: {category.Name}, Created Date: {category.CreatedDate}");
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

        // 4. Update Category
        public void UpdateCategory()
        {
            try
            {
                Console.WriteLine("Please enter Category ID to update:");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ValidationException(Messages.EmptyCategoryId);
                }

                if (!int.TryParse(input, out int id))
                {
                    throw new ValidationException(Messages.InvalidCategoryId);
                }

                var data = _categoryService.GetCategoryById(id);

                Console.WriteLine($"Current Category name: {data.Name}");
                Console.WriteLine("Please enter new Category name:");
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ValidationException(Messages.EmptyCategoryName);
                }

                _categoryService.UpdateCategory(id, new Category { Name = name });

                Console.WriteLine("Category updated successfully.");
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (AlreadyExsistException ex)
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

        // 5. Get Category By ID
        public void GetCategoryById()
        {
            try
            {
                Console.WriteLine("Please enter Category ID:");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ValidationException(Messages.EmptyCategoryId);
                }

                if (!int.TryParse(input, out int id))
                {
                    throw new ValidationException(Messages.InvalidCategoryId);
                }

                var category = _categoryService.GetCategoryById(id);

                Console.WriteLine($"ID: {category.Id}");
                Console.WriteLine($"Name: {category.Name}");
                Console.WriteLine($"Created Date: {category.CreatedDate}");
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

        // 6. Sort Categories By Name
        public void SortCategoriesByName()
        {
            try
            {
                var result = _categoryService.SortCategoriesByName();

                Console.WriteLine("Sorted Categories (A-Z):");

                foreach (var category in result)
                {
                    Console.WriteLine($"ID: {category.Id}, Name: {category.Name}, Created Date: {category.CreatedDate}");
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

        // 7. Search Categories By Name
        public void SearchCategoriesByName()
        {
            try
            {
                Console.WriteLine("Please enter Category name to search:");
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ValidationException(Messages.EmptySearchText);
                }

                var result = _categoryService.SearchCategoriesByName(name);

                Console.WriteLine("Search results:");

                foreach (var category in result)
                {
                    Console.WriteLine($"ID: {category.Id}, Name: {category.Name}, Created Date: {category.CreatedDate}");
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
    }
}