using System.ComponentModel.DataAnnotations;
using QuickBite.API.Attributes;

namespace QuickBite.API.Models.DTOs
{
    /// <summary>
    /// Query parameters for filtering and pagination of menu items
    /// </summary>
    public class MenuItemQueryParameters
    {
        /// <summary>
        /// Page number for pagination (1-based)
        /// </summary>
        /// <example>1</example>
        [Range(1, int.MaxValue, ErrorMessage = "Page number must be greater than 0")]
        public int Page { get; set; } = 1;

        /// <summary>
        /// Number of items per page
        /// </summary>
        /// <example>10</example>
        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// Filter by category
        /// </summary>
        /// <example>Main Course</example>
        [ValidCategory]
        public string? Category { get; set; }

        /// <summary>
        /// Filter by dietary tag
        /// </summary>
        /// <example>Vegetarian</example>
        [ValidDietaryTag]
        public string? DietaryTag { get; set; }

        /// <summary>
        /// Filter by availability status
        /// </summary>
        /// <example>true</example>
        public bool? IsAvailable { get; set; }

        /// <summary>
        /// Minimum price filter
        /// </summary>
        /// <example>5.00</example>
        [Range(0.01, 999.99, ErrorMessage = "Minimum price must be between $0.01 and $999.99")]
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// Maximum price filter
        /// </summary>
        /// <example>50.00</example>
        [Range(0.01, 999.99, ErrorMessage = "Maximum price must be between $0.01 and $999.99")]
        public decimal? MaxPrice { get; set; }

        /// <summary>
        /// Search term for name or description
        /// </summary>
        /// <example>burger</example>
        [StringLength(100, ErrorMessage = "Search term cannot exceed 100 characters")]
        public string? Search { get; set; }

        /// <summary>
        /// Field to sort by
        /// </summary>
        /// <example>name</example>
        public string SortBy { get; set; } = "name";

        /// <summary>
        /// Sort direction (asc or desc)
        /// </summary>
        /// <example>asc</example>
        public string SortOrder { get; set; } = "asc";

        /// <summary>
        /// Minimum average rating filter
        /// </summary>
        /// <example>4.0</example>
        [Range(0.0, 5.0, ErrorMessage = "Minimum rating must be between 0.0 and 5.0")]
        public decimal? MinRating { get; set; }

        /// <summary>
        /// Filter items with ratings only
        /// </summary>
        /// <example>true</example>
        public bool? HasRating { get; set; }

        /// <summary>
        /// Get calculated offset for database queries
        /// </summary>
        public int Offset => (Page - 1) * PageSize;

        /// <summary>
        /// Validate that MinPrice is not greater than MaxPrice
        /// </summary>
        public bool IsPriceRangeValid()
        {
            if (MinPrice.HasValue && MaxPrice.HasValue)
            {
                return MinPrice <= MaxPrice;
            }
            return true;
        }

        /// <summary>
        /// Validate sort parameters
        /// </summary>
        public bool IsSortValid()
        {
            var validSortFields = new[] { "name", "price", "category", "rating", "ordercount", "createdat", "updatedat" };
            var validSortOrders = new[] { "asc", "desc" };

            return validSortFields.Contains(SortBy.ToLowerInvariant()) && 
                   validSortOrders.Contains(SortOrder.ToLowerInvariant());
        }
    }
}