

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
                throw new ArgumentNullException(nameof(categoryId), "Category ID cannot be null");
            }
            var data = _categoryRepository.GetById(categoryId.Value);
            if (data == null)
            {
                throw new NotFoundException($"Category with {categoryId} not found");
            }
            _categoryRepository.Delete(data);
        }

        public List<Category> GetAllCategories()
        {
            return _categoryRepository.GetAll();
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
            throw new NotImplementedException();
        }

        public List<Category> SortCategoriesByName()
        {
            throw new NotImplementedException();
        }

        public void UpdateCategory(int? categoryId, Category category)
        {
            var data = GetCategoryById(categoryId);

            if (category == null)
            {
                throw new ArgumentNullException(nameof(category));
            }

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                throw new ValidationException("Category name cannot be empty.");
            }

            data.Name = category.Name.Trim();
        }
    }
}
