using MiniProject.Controllers;
using Service.Helpers.Enums;
using Service.Helpers.Constants;

CategoryController categoryController = new CategoryController();
ProductController productController = new ProductController();

while (true)
{
    GetMenu();

    Console.WriteLine("Please select an option:");

    if (!int.TryParse(Console.ReadLine(), out int operation))
    {
        Console.WriteLine(Messages.InvalidMenuInput);
        continue;
    }

    if (operation == 0)
    {
        Console.WriteLine("Application closed successfully.");
        break;
    }

    switch (operation)
    {
        case (int)Oparation.CreateCategory:
            categoryController.CreateCategory();
            break;

        case (int)Oparation.DeleteCategoryById:
            categoryController.DeleteCategory();
            break;

        case (int)Oparation.GetAllCategories:
            categoryController.GetAllCategories();
            break;

        case (int)Oparation.UpdateCategory:
            categoryController.UpdateCategory();
            break;

        case (int)Oparation.GetCategoryById:
            categoryController.GetCategoryById();
            break;

        case (int)Oparation.SortCategoriesByName:
            categoryController.SortCategoriesByName();
            break;

        case (int)Oparation.SearchCategoriesByName:
            categoryController.SearchCategoriesByName();
            break;

        case (int)Oparation.CreateProduct:
            productController.CreateProduct();
            break;

        case (int)Oparation.UpdateProduct:
            productController.UpdateProduct();
            break;

        case (int)Oparation.DeleteProductById:
            productController.DeleteProductById();
            break;

        case (int)Oparation.GetProductById:
            productController.GetProductById();
            break;

        case (int)Oparation.SearchProductsByName:
            productController.SearchProductsByName();
            break;

        case (int)Oparation.FilterProductsByCategoryName:
            productController.FilterProductsByCategoryName();
            break;

        case (int)Oparation.SortProductsByPrice:
            productController.SortProductsByPrice();
            break;

        case (int)Oparation.GetAllProducts:
            productController.GetAllProducts();
            break;

        default:
            Console.WriteLine(Messages.InvalidOperation);
            break;
    }
}

static void GetMenu()
{
    Console.WriteLine("\n========== SHOP APPLICATION ==========");

    Console.WriteLine("\n---------- CATEGORY OPERATIONS ----------");
    Console.WriteLine("1. Create Category");
    Console.WriteLine("2. Delete Category By ID");
    Console.WriteLine("3. Get All Categories");
    Console.WriteLine("4. Update Category");
    Console.WriteLine("5. Get Category By ID");
    Console.WriteLine("6. Sort Categories By Name");
    Console.WriteLine("7. Search Categories By Name");

    Console.WriteLine("\n---------- PRODUCT OPERATIONS ----------");
    Console.WriteLine("8. Create Product");
    Console.WriteLine("9. Update Product");
    Console.WriteLine("10. Delete Product By ID");
    Console.WriteLine("11. Get Product By ID");
    Console.WriteLine("12. Search Products By Name");
    Console.WriteLine("13. Filter Products By Category Name");
    Console.WriteLine("14. Sort Products By Price");
    Console.WriteLine("15. Get All Products");

    Console.WriteLine("\n0. Exit");
    Console.WriteLine("======================================");
}