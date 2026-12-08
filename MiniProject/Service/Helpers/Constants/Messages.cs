namespace Service.Helpers.Constants
{
    public static class Messages
    {
        // General Messages

        public const string EmptySearchText = "Search text cannot be empty.";
        public const string EmptyInput = "Input cannot be empty.";
        public const string InvalidOperation = "Invalid operation.";
        public const string InvalidMenuInput = "Please enter a valid number.";


        // Category Exception Messages

        public const string NullCategory = "Category cannot be null.";

        public const string EmptyCategoryName = "Category name cannot be empty.";

        public const string NullCategoryId = "Category ID cannot be null.";

        public const string EmptyCategoryId = "Category ID cannot be empty.";

        public const string InvalidCategoryId = "Please enter a valid Category ID.";

        public const string NonPositiveCategoryId = "Category ID must be greater than zero.";

        public const string CategoryNotFound = "Category with ID {0} was not found.";

        public const string CategoryAlreadyExists = "Category '{0}' already exists.";

        public const string EmptyCategoryList = "There are no categories available.";

        public const string CategoryHasProducts = "Category '{0}' cannot be deleted because it contains products.";

        public const string CategorySearchNotFound = "No categories matching '{0}' were found.";

        public const string CategoryNameNotFound = "Category '{0}' was not found.";

        public const string CategoryHasNoProducts = "Category '{0}' has no products.";


        // Product Exception Messages

        public const string NullProduct = "Product cannot be null.";

        public const string EmptyProductName = "Product name cannot be empty.";

        public const string NullProductId = "Product ID cannot be null.";

        public const string EmptyProductId = "Product ID cannot be empty.";

        public const string InvalidProductId = "Please enter a valid Product ID.";

        public const string NonPositiveProductId = "Product ID must be greater than zero.";

        public const string InvalidProductCount = "Please enter a valid Product count.";

        public const string NegativeProductCount = "Product count cannot be negative.";

        public const string InvalidProductPrice = "Please enter a valid Product price.";

        public const string NegativeProductPrice = "Product price cannot be negative.";

        public const string ProductNotFound = "Product with ID {0} was not found.";

        public const string EmptyProductList = "There are no products available.";

        public const string ProductSearchNotFound = "No products matching '{0}' were found.";

        //additional validations 

        public const string CategoryNameContainsDigit = "Category name cannot contain digits.";

        public const string ProductAlreadyExists = "Product '{0}' already exists.";

        public const string InvalidConfirmation = "Please enter Y or N.";

        public const string DeleteCancelled = "Delete operation cancelled.";

        public const string NoChangesMade = "No changes were made.";

        public const string CategoryNameUnchanged = "Category already has this name.";
    }
}