

using Domain.Models;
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
        public void CreateCategory()
        {
            try
            {
                Console.WriteLine("Please enter Category name");
                string name = Console.ReadLine();
                Console.WriteLine("Please enter Category capacity");
                int capacity = int.Parse(Console.ReadLine());

                _categoryService.CreateCategory(new Category { Name = name, Capacity = capacity });
            }
            catch(NotFoundException ex) 
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }

        }
        public void DeleteCategory()
        {
            try
            {
                Console.WriteLine("Please enter Category ID to delete");
                int id = int.Parse(Console.ReadLine());
                _categoryService.DeleteCategory(id);
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public void GetAllCategories()
        {
            try
            {
               var result = _categoryService.GetAllCategories();
                foreach (var category in result)
                {
                    Console.WriteLine($"Category Name : {category.Name}, Capacity: {category.Capacity}");
                }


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
