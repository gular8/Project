

using Domain.Models;
using Repository.Repositories.IRepositories;

namespace Service.Services.IServices
{
    public interface ICategoryService 
    {
        void CreateCategory(Category category);   
        void DeleteCategory(int? categoryId);
        void UpdateCategory(int? categoryId, Category category);
        Category GetCategoryById(int? categoryId);
        List<Category> SortCategoriesByName();
        List<Category> SearchCategoriesByName(string categoryName);
        List<Category> GetAllCategories();


    }
}
