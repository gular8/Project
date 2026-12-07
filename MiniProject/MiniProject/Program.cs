// See https://aka.ms/new-console-template for more information
using Domain.Models;
using MiniProject.Controllers;
using Service.Helpers.Enums;

Console.WriteLine("Hello, World!");

CategoryController controller = new CategoryController();
while (true)
{
    GetMenu();
    Console.WriteLine("Please select an option: ");
    int operation = int.Parse(Console.ReadLine());
    switch (operation)
    {
        case (int)Oparation.CreateCategory:
            controller.CreateCategory();
            break;
        case (int)Oparation.DeleteCategoryById:
            controller.DeleteCategory();
            break;
        case (int)Oparation.GetAllCategories:
            controller.GetAllCategories();
            break;
        default:
            Console.WriteLine("Invalid option; please try again...");
            break;
    }
}





static void GetMenu()
{
    Console.WriteLine($"CreateCategory-1, DeleteCategory-2,GetAllCategories-3");
}