using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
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
                "Please enter Category name:".WriteInput();
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ValidationException(Messages.EmptyCategoryName);
                }

                _categoryService.CreateCategory(new Category { Name = name });

                "Category created successfully.".WriteSuccess();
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

        // 2. Delete Category
        public void DeleteCategory()
        {
            try
            {
                "Please enter Category ID to delete:".WriteInput();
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

                $"Are you sure you want to delete '{data.Name}'? (Y/N)".WriteWarning();

                string? answer = Console.ReadLine()?.Trim();

                if (string.Equals(answer, "Y", StringComparison.OrdinalIgnoreCase))
                {
                    _categoryService.DeleteCategory(id);

                    "Category deleted successfully.".WriteSuccess();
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
            catch (CategoryHasProductException ex)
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

        // 3. Get All Categories
        public void GetAllCategories()
        {
            try
            {
                var result = _categoryService.GetAllCategories();

                foreach (var category in result)
                {
                    $"ID: {category.Id}, Name: {category.Name}, Created Date: {category.CreatedDate}".WriteInfo();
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

        // 4. Update Category
        public void UpdateCategory()
        {
            try
            {
                "Please enter Category ID to update:".WriteInput();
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

                $"Current Category name: {data.Name}".WriteInfo();
                "Please enter new Category name or press Enter to keep the current name:".WriteInput();

                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Messages.NoChangesMade.WriteWarning();
                    GetAllCategories();
                    return;
                }

                _categoryService.UpdateCategory(id, new Category { Name = name });

                "Category updated successfully.".WriteSuccess();

                GetAllCategories();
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
            catch (Exception ex)
            {
                ex.Message.WriteError();
            }
        }

        // 5. Get Category By ID
        public void GetCategoryById()
        {
            try
            {
                "Please enter Category ID:".WriteInput();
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

                $"ID: {category.Id}".WriteInfo();
                $"Name: {category.Name}".WriteInfo();
                $"Created Date: {category.CreatedDate}".WriteInfo();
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

        // 6. Sort Categories By Name
        public void SortCategoriesByName()
        {
            try
            {
                var result = _categoryService.SortCategoriesByName();

                "Sorted Categories (A-Z):".WriteInfo();

                foreach (var category in result)
                {
                    $"ID: {category.Id}, Name: {category.Name}, Created Date: {category.CreatedDate}".WriteInfo();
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

        // 7. Search Categories By Name
        public void SearchCategoriesByName()
        {
            try
            {
                "Please enter Category name to search:".WriteInput();
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ValidationException(Messages.EmptySearchText);
                }

                var result = _categoryService.SearchCategoriesByName(name);

                "Search results:".WriteInfo();

                foreach (var category in result)
                {
                    $"ID: {category.Id}, Name: {category.Name}, Created Date: {category.CreatedDate}".WriteInfo();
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
    }
}