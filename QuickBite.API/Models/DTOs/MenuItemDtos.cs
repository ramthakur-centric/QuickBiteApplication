using System.ComponentModel.DataAnnotations;
using QuickBite.API.Attributes;

namespace QuickBite.API.Models.DTOs
{
    /// <summary>
    /// Data Transfer Object for creating a new menu item
    /// </summary>
    public class CreateMenuItemDto
    {
        /// <summary>
        /// Display name of the food item
        /// </summary>
        /// <example>Classic Burger</example>
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 100 characters")]
        [ValidMenuItemName]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Detailed description of the food item
        /// </summary>
        /// <example>Juicy beef patty with lettuce, tomato, and cheese</example>
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        /// <summary>
        /// Cost of the item in USD
        /// </summary>
        /// <example>12.99</example>
        [Required(ErrorMessage = "Price is required")]
        [ValidPrice(0.01, 999.99)]
        public decimal Price { get; set; }

        /// <summary>
        /// Food category classification
        /// </summary>
        /// <example>Main Course</example>
        [Required(ErrorMessage = "Category is required")]
        [ValidCategory]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Dietary restrictions/preferences
        /// </summary>
        /// <example>Vegetarian</example>
        [ValidDietaryTag]
        public string? DietaryTag { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for updating an existing menu item
    /// </summary>
    public class UpdateMenuItemDto
    {
        /// <summary>
        /// Display name of the food item
        /// </summary>
        /// <example>Classic Burger Deluxe</example>
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 100 characters")]
        [ValidMenuItemName]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Detailed description of the food item
        /// </summary>
        /// <example>Premium beef patty with lettuce, tomato, cheese, and special sauce</example>
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        /// <summary>
        /// Cost of the item in USD
        /// </summary>
        /// <example>15.99</example>
        [Required(ErrorMessage = "Price is required")]
        [ValidPrice(0.01, 999.99)]
        public decimal Price { get; set; }

        /// <summary>
        /// Food category classification
        /// </summary>
        /// <example>Main Course</example>
        [Required(ErrorMessage = "Category is required")]
        [ValidCategory]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Dietary restrictions/preferences
        /// </summary>
        /// <example>Gluten-Free</example>
        [ValidDietaryTag]
        public string? DietaryTag { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for menu item responses
    /// </summary>
    public class MenuItemResponseDto
    {
        /// <summary>
        /// Unique identifier for the menu item
        /// </summary>
        /// <example>1</example>
        public int Id { get; set; }

        /// <summary>
        /// Display name of the food item
        /// </summary>
        /// <example>Classic Burger</example>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Detailed description of the food item
        /// </summary>
        /// <example>Juicy beef patty with lettuce, tomato, and cheese</example>
        public string? Description { get; set; }

        /// <summary>
        /// Cost of the item in USD
        /// </summary>
        /// <example>12.99</example>
        public decimal Price { get; set; }

        /// <summary>
        /// Food category classification
        /// </summary>
        /// <example>Main Course</example>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Dietary restrictions/preferences
        /// </summary>
        /// <example>Vegetarian</example>
        public string? DietaryTag { get; set; }

        /// <summary>
        /// Timestamp when the menu item was created
        /// </summary>
        /// <example>2025-09-20T06:30:39.238Z</example>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Timestamp when the menu item was last updated
        /// </summary>
        /// <example>2025-09-20T06:30:39.238Z</example>
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// Paginated response for menu items collection
    /// </summary>
    public class PaginatedMenuItemsResponseDto
    {
        /// <summary>
        /// Collection of menu items
        /// </summary>
        public IEnumerable<MenuItemResponseDto> Items { get; set; } = new List<MenuItemResponseDto>();

        /// <summary>
        /// Current page number (1-based)
        /// </summary>
        /// <example>1</example>
        public int PageNumber { get; set; }

        /// <summary>
        /// Number of items per page
        /// </summary>
        /// <example>10</example>
        public int PageSize { get; set; }

        /// <summary>
        /// Total number of items across all pages
        /// </summary>
        /// <example>25</example>
        public int TotalItems { get; set; }

        /// <summary>
        /// Total number of pages
        /// </summary>
        /// <example>3</example>
        public int TotalPages { get; set; }

        /// <summary>
        /// Indicates if there are more pages available
        /// </summary>
        /// <example>true</example>
        public bool HasNextPage { get; set; }

        /// <summary>
        /// Indicates if there are previous pages available
        /// </summary>
        /// <example>false</example>
        public bool HasPreviousPage { get; set; }
    }

    /// <summary>
    /// DTO containing comprehensive statistics about menu items
    /// </summary>
    public class MenuItemStatsDto
    {
        /// <summary>
        /// Total number of menu items
        /// </summary>
        /// <example>45</example>
        public int TotalItems { get; set; }

        /// <summary>
        /// Number of available menu items
        /// </summary>
        /// <example>38</example>
        public int AvailableItems { get; set; }

        /// <summary>
        /// Number of unavailable menu items
        /// </summary>
        /// <example>7</example>
        public int UnavailableItems { get; set; }

        /// <summary>
        /// Average price across all menu items
        /// </summary>
        /// <example>15.50</example>
        public decimal AveragePrice { get; set; }

        /// <summary>
        /// Highest priced menu item
        /// </summary>
        /// <example>29.99</example>
        public decimal HighestPrice { get; set; }

        /// <summary>
        /// Lowest priced menu item
        /// </summary>
        /// <example>4.99</example>
        public decimal LowestPrice { get; set; }

        /// <summary>
        /// Most popular menu item (highest order count)
        /// </summary>
        public MenuItemResponseDto? MostPopularItem { get; set; }

        /// <summary>
        /// Distribution of items by category
        /// </summary>
        /// <example>{"Appetizers": 8, "Main Course": 15, "Desserts": 12, "Beverages": 10}</example>
        public Dictionary<string, int> CategoryDistribution { get; set; } = new();

        /// <summary>
        /// Average rating across all menu items
        /// </summary>
        /// <example>4.2</example>
        public decimal AverageRating { get; set; }

        /// <summary>
        /// Total number of orders across all items
        /// </summary>
        /// <example>1247</example>
        public long TotalOrders { get; set; }
    }
}