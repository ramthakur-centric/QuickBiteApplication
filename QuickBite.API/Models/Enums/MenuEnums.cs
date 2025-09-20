using System.ComponentModel;

namespace QuickBite.API.Models.Enums
{
    /// <summary>
    /// Enumeration of food categories available in the restaurant
    /// </summary>
    public enum FoodCategory
    {
        /// <summary>
        /// Appetizers and starters
        /// </summary>
        [Description("Appetizer")]
        Appetizer = 1,

        /// <summary>
        /// Main course dishes
        /// </summary>
        [Description("Main Course")]
        MainCourse = 2,

        /// <summary>
        /// Salads and fresh dishes
        /// </summary>
        [Description("Salad")]
        Salad = 3,

        /// <summary>
        /// Soups and broths
        /// </summary>
        [Description("Soup")]
        Soup = 4,

        /// <summary>
        /// Desserts and sweet treats
        /// </summary>
        [Description("Dessert")]
        Dessert = 5,

        /// <summary>
        /// Beverages and drinks
        /// </summary>
        [Description("Beverage")]
        Beverage = 6,

        /// <summary>
        /// Side dishes and accompaniments
        /// </summary>
        [Description("Side Dish")]
        SideDish = 7,

        /// <summary>
        /// Pizza varieties
        /// </summary>
        [Description("Pizza")]
        Pizza = 8,

        /// <summary>
        /// Pasta dishes
        /// </summary>
        [Description("Pasta")]
        Pasta = 9,

        /// <summary>
        /// Seafood specialties
        /// </summary>
        [Description("Seafood")]
        Seafood = 10
    }

    /// <summary>
    /// Enumeration of dietary tags for menu items
    /// </summary>
    public enum DietaryTag
    {
        /// <summary>
        /// No specific dietary restrictions
        /// </summary>
        [Description("None")]
        None = 0,

        /// <summary>
        /// Suitable for vegetarians (no meat, fish, or poultry)
        /// </summary>
        [Description("Vegetarian")]
        Vegetarian = 1,

        /// <summary>
        /// Suitable for vegans (no animal products)
        /// </summary>
        [Description("Vegan")]
        Vegan = 2,

        /// <summary>
        /// Contains no gluten
        /// </summary>
        [Description("Gluten-Free")]
        GlutenFree = 3,

        /// <summary>
        /// Contains no dairy products
        /// </summary>
        [Description("Dairy-Free")]
        DairyFree = 4,

        /// <summary>
        /// Contains no nuts
        /// </summary>
        [Description("Nut-Free")]
        NutFree = 5,

        /// <summary>
        /// Low in carbohydrates
        /// </summary>
        [Description("Low-Carb")]
        LowCarb = 6,

        /// <summary>
        /// Ketogenic diet friendly
        /// </summary>
        [Description("Keto")]
        Keto = 7,

        /// <summary>
        /// Paleo diet friendly
        /// </summary>
        [Description("Paleo")]
        Paleo = 8,

        /// <summary>
        /// Halal certified
        /// </summary>
        [Description("Halal")]
        Halal = 9,

        /// <summary>
        /// Kosher certified
        /// </summary>
        [Description("Kosher")]
        Kosher = 10,

        /// <summary>
        /// Spicy food item
        /// </summary>
        [Description("Spicy")]
        Spicy = 11
    }
}