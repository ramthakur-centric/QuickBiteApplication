using System.ComponentModel.DataAnnotations;

namespace QuickBite.API.Attributes
{
    /// <summary>
    /// Validation attribute to ensure the category is from a predefined list
    /// </summary>
    public class ValidCategoryAttribute : ValidationAttribute
    {
        private static readonly string[] ValidCategories = 
        {
            "Appetizer", "Main Course", "Salad", "Soup", "Dessert", 
            "Beverage", "Side Dish", "Pizza", "Pasta", "Seafood"
        };

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult("Category is required.");
            }

            var category = value.ToString();
            if (!ValidCategories.Contains(category, StringComparer.OrdinalIgnoreCase))
            {
                return new ValidationResult($"Category '{category}' is not valid. Valid categories are: {string.Join(", ", ValidCategories)}");
            }

            return ValidationResult.Success;
        }
    }

    /// <summary>
    /// Validation attribute to ensure the dietary tag is from a predefined list
    /// </summary>
    public class ValidDietaryTagAttribute : ValidationAttribute
    {
        private static readonly string[] ValidDietaryTags = 
        {
            "Vegetarian", "Vegan", "Gluten-Free", "Dairy-Free", "Nut-Free",
            "Low-Carb", "Keto", "Paleo", "Halal", "Kosher", "Spicy", "High-Protein"
        };

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Dietary tag is optional, so null or empty is valid
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            var dietaryTag = value.ToString()!;
            if (!ValidDietaryTags.Contains(dietaryTag, StringComparer.OrdinalIgnoreCase))
            {
                return new ValidationResult($"Dietary tag '{dietaryTag}' is not valid. Valid dietary tags are: {string.Join(", ", ValidDietaryTags)}");
            }

            return ValidationResult.Success;
        }
    }

    /// <summary>
    /// Validation attribute to ensure the price is within restaurant-appropriate range
    /// </summary>
    public class ValidPriceAttribute : ValidationAttribute
    {
        private readonly decimal _minimum;
        private readonly decimal _maximum;

        public ValidPriceAttribute(double minimum = 0.01, double maximum = 999.99)
        {
            _minimum = (decimal)minimum;
            _maximum = (decimal)maximum;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return new ValidationResult("Price is required.");
            }

            if (decimal.TryParse(value.ToString(), out decimal price))
            {
                if (price < _minimum || price > _maximum)
                {
                    return new ValidationResult($"Price must be between ${_minimum:F2} and ${_maximum:F2}.");
                }

                // Ensure price has at most 2 decimal places (currency format)
                if (decimal.Round(price, 2) != price)
                {
                    return new ValidationResult("Price must have at most 2 decimal places.");
                }

                return ValidationResult.Success;
            }

            return new ValidationResult("Price must be a valid decimal number.");
        }
    }

    /// <summary>
    /// Validation attribute to ensure menu item name is properly formatted
    /// </summary>
    public class ValidMenuItemNameAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult("Name is required.");
            }

            var name = value.ToString()!;
            
            // Ensure name doesn't start or end with whitespace
            if (name != name.Trim())
            {
                return new ValidationResult("Menu item name cannot start or end with whitespace.");
            }

            return ValidationResult.Success;
        }
    }

    /// <summary>
    /// Validation attribute for business hours constraint
    /// </summary>
    public class BusinessHoursAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var currentTime = DateTime.Now.TimeOfDay;
            var businessStart = new TimeSpan(8, 0, 0); // 8:00 AM
            var businessEnd = new TimeSpan(22, 0, 0);   // 10:00 PM

            if (currentTime < businessStart || currentTime > businessEnd)
            {
                return new ValidationResult("Menu items can only be modified during business hours (8:00 AM - 10:00 PM).");
            }

            return ValidationResult.Success;
        }
    }
}