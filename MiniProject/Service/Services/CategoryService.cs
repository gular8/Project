using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services.IServices;

namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        public CategoryService()
        {
            _categoryRepository = new CategoryRepository();
            _productRepository = new ProductRepository();
        }

        public void CreateCategory(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), Messages.NullCategory);
            }

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                throw new ValidationException(Messages.EmptyCategoryName);
            }

            string name = category.Name.Trim();

            if (name.Any(char.IsDigit))
            {
                throw new ValidationException(Messages.CategoryNameContainsDigit);
            }

            bool isExist = _categoryRepository.GetAll().Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));

            if (isExist)
            {
                throw new AlreadyExsistException(string.Format(Messages.CategoryAlreadyExists, name));
            }

            category.Name = name;

            _categoryRepository.Create(category);
        }

        public void DeleteCategory(int? categoryId)
        {
            if (categoryId == null)
            {
                throw new ArgumentNullException(nameof(categoryId), Messages.NullCategoryId);
            }

            if (categoryId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(categoryId), Messages.NonPositiveCategoryId);
            }

            var data = _categoryRepository.GetById(categoryId.Value);

            if (data == null)
            {
                throw new NotFoundException(string.Format(Messages.CategoryNotFound, categoryId));
            }

            bool hasProducts = _productRepository.GetAll().Any(p => p.Category != null && p.Category.Id == data.Id);

            if (hasProducts)
            {
                throw new CategoryHasProductException(string.Format(Messages.CategoryHasProducts, data.Name));
            }

            _categoryRepository.Delete(data);
        }

        public List<Category> GetAllCategories()
        {
            var categories = _categoryRepository.GetAll();

            if (categories == null || categories.Count == 0)
            {
                throw new EmptyListException(Messages.EmptyCategoryList);
            }

            return categories;
        }

        public Category GetCategoryById(int? categoryId)
        {
            if (categoryId == null)
            {
                throw new ArgumentNullException(nameof(categoryId), Messages.NullCategoryId);
            }

            if (categoryId.Value <= 0)
            {
                throw new ValidationException(Messages.NonPositiveCategoryId);
            }

            var data = _categoryRepository.GetById(categoryId.Value);

            if (data == null)
            {
                throw new NotFoundException(string.Format(Messages.CategoryNotFound, categoryId));
            }

            return data;
        }

        public List<Category> SearchCategoriesByName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                throw new ValidationException(Messages.EmptySearchText);
            }

            categoryName = categoryName.Trim();

            var categories = GetAllCategories();

            var result = categories.Where(c => c.Name.Contains(categoryName, StringComparison.OrdinalIgnoreCase)).ToList();

            if (result.Count == 0)
            {
                throw new NotFoundException(string.Format(Messages.CategorySearchNotFound, categoryName));
            }

            return result;
        }

        public List<Category> SortCategoriesByName()
        {
            var categories = GetAllCategories();

            return categories.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public void UpdateCategory(int? categoryId, Category category)
        {
            var data = GetCategoryById(categoryId);

            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), Messages.NullCategory);
            }

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                throw new ValidationException(Messages.EmptyCategoryName);
            }

            string newName = category.Name.Trim();

            if (newName.Any(char.IsDigit))
            {
                throw new ValidationException(Messages.CategoryNameContainsDigit);
            }

            if (string.Equals(data.Name, newName, StringComparison.OrdinalIgnoreCase))
            {
                throw new AlreadyExsistException(Messages.CategoryNameUnchanged);
            }

            bool isExist = _categoryRepository.GetAll().Any(c => c.Id != data.Id && string.Equals(c.Name, newName, StringComparison.OrdinalIgnoreCase));

            if (isExist)
            {
                throw new AlreadyExsistException(string.Format(Messages.CategoryAlreadyExists, newName));
            }

            data.Name = newName;

            _categoryRepository.Update(data);
        }
    }
}