


using Domain.Models;
using Repository.Repositories.IRepositories;

namespace Service.Services.IServices
{
    public interface IProductsService
    {
        void CreateProduct(Product product, int? categoryId);

        void UpdateProduct(int? productId,Product product,int? categoryId);

        void DeleteProductById(int? productId);

        Product GetProductById(int? productId);

        List<Product> SearchProductsByName(string productName);

        List<Product> FilterProductsByCategoryName(string categoryName);

        List<Product> SortProductsByPrice();

        List<Product> GetAllProducts();
    }
}
