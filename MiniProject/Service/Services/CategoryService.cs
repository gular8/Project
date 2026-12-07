

using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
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
                throw new ArgumentNullException(nameof(category));
            }

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                throw new ValidationException("Category name cannot be empty.");
            }

            category.Name = category.Name.Trim();

            _categoryRepository.Create(category);
        }

        public void DeleteCategory(int? categoryId)
        {
            if (categoryId == null)
            {
                throw new ArgumentNullException(nameof(categoryId), "Category ID cannot be null.");
            }

            if (categoryId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(categoryId),"Category ID must be greater than zero.");
            }

            var data = _categoryRepository.GetById(categoryId.Value);

            if (data == null)
            {
                throw new NotFoundException($"Category with ID {categoryId} was not found.");
            }

            bool hasProducts = _productRepository.GetAll()
                .Any(p => p.Category != null && p.Category.Id == data.Id);

            if (hasProducts)
            {
                throw new CategoryHasProductException($"Category '{data.Name}' cannot be deleted " + "because it contains products.");
            }

            _categoryRepository.Delete(data);
        }

        public List<Category> GetAllCategories()
        {
            var categories = _categoryRepository.GetAll();

            if (categories == null || categories.Count == 0)
            {
                throw new EmptyListException("There are no categories available.");
            }

            return categories;
        }

        public Category GetCategoryById(int? categoryId)
        {
            if (categoryId == null)
            {
                throw new ArgumentNullException(nameof(categoryId),"Category ID cannot be null.");
            }

            if (categoryId.Value <= 0)
            {
                throw new ValidationException("Category ID must be greater than zero.");
            }

            var data = _categoryRepository.GetById(categoryId.Value);

            if (data == null)
            {
                throw new NotFoundException($"Category with ID {categoryId} was not found.");
            }

            return data;
        }

        public List<Category> SearchCategoriesByName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                throw new ValidationException("Search text cannot be empty.");
            }

            categoryName = categoryName.Trim();

            var categories = GetAllCategories();

            var result = categories.Where(c => c.Name.Contains(categoryName,StringComparison.OrdinalIgnoreCase)).ToList();

            if (result.Count == 0)
            {
                throw new NotFoundException($"No categories matching '{categoryName}' were found.");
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
                throw new ArgumentNullException(nameof(category), "Category cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                throw new ValidationException("Category name cannot be empty.");
            }

            string newName = category.Name.Trim();

            bool isExist = _categoryRepository.GetAll()
                .Any(c => c.Id != data.Id && string.Equals(c.Name,newName,StringComparison.OrdinalIgnoreCase));

            if (isExist)
            {
                throw new AlreadyExsistException($"Category '{newName}' already exists.");
            }

            data.Name = newName;
        }
    }
}
