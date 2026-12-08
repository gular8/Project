using MiniProject.Controllers;
using Service.Helpers.Enums;
using Service.Helpers.Constants;
using Service.Helpers.Extensions;

CategoryController categoryController = new CategoryController();
ProductController productController = new ProductController();

while (true)
{
    Console.Clear();

    GetMenu();

    "Please select an option:".WriteInput();

    if (!int.TryParse(Console.ReadLine(), out int operation))
    {
        Messages.InvalidMenuInput.WriteError();

        "\nPress Enter to return to the main menu...".WriteWarning();
        Console.ReadLine();

        continue;
    }

    if (operation == 0)
    {
        "Application closed successfully.".WriteSuccess();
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
            Messages.InvalidOperation.WriteError();
            break;
    }

    "\nPress Enter to return to the main menu...".WriteWarning();
    Console.ReadLine();
}

static void GetMenu()
{
    "\n========== SHOP APPLICATION ==========".WriteMenu();

    "\n---------- CATEGORY OPERATIONS ----------".WriteMenu();

    "1. Create Category".WriteMenu();
    "2. Delete Category By ID".WriteMenu();
    "3. Get All Categories".WriteMenu();
    "4. Update Category".WriteMenu();
    "5. Get Category By ID".WriteMenu();
    "6. Sort Categories By Name".WriteMenu();
    "7. Search Categories By Name".WriteMenu();

    "\n---------- PRODUCT OPERATIONS ----------".WriteMenu();

    "8. Create Product".WriteMenu();
    "9. Update Product".WriteMenu();
    "10. Delete Product By ID".WriteMenu();
    "11. Get Product By ID".WriteMenu();
    "12. Search Products By Name".WriteMenu();
    "13. Filter Products By Category Name".WriteMenu();
    "14. Sort Products By Price".WriteMenu();
    "15. Get All Products".WriteMenu();

    "\n0. Exit".WriteWarning();
    "======================================".WriteMenu();
}