using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuickBite.API.Models.Enums;

namespace QuickBite.API.Models
{
    /// <summary>
    /// Represents a menu item in the QuickBite restaurant system
    /// </summary>
    [Table("MenuItems")]
    public class MenuItem
    {
        /// <summary>
        /// Unique identifier for the menu item
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// Display name of the food item
        /// </summary>
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 100 characters")]
        [Column(TypeName = "NVARCHAR(100)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Detailed description of the food item
        /// </summary>
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        [Column(TypeName = "NVARCHAR(500)")]
        public string? Description { get; set; }

        /// <summary>
        /// Cost of the item in USD with precision for currency
        /// </summary>
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 999.99, ErrorMessage = "Price must be between $0.01 and $999.99")]
        [Column(TypeName = "DECIMAL(10,2)")]
        public decimal Price { get; set; }

        /// <summary>
        /// Food category classification
        /// </summary>
        [Required(ErrorMessage = "Category is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Category must be between 1 and 50 characters")]
        [Column(TypeName = "NVARCHAR(50)")]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Dietary restrictions/preferences (e.g., Vegan, Gluten-Free, Vegetarian)
        /// </summary>
        [StringLength(100, ErrorMessage = "Dietary tag cannot exceed 100 characters")]
        [Column(TypeName = "NVARCHAR(100)")]
        public string? DietaryTag { get; set; }

        /// <summary>
        /// Timestamp when the menu item was created (UTC)
        /// </summary>
        [Required]
        [Column(TypeName = "DATETIME")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Timestamp when the menu item was last updated (UTC)
        /// </summary>
        [Required]
        [Column(TypeName = "DATETIME")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Indicates if the menu item is currently available
        /// </summary>
        [Column(TypeName = "BOOLEAN")]
        public bool IsAvailable { get; set; } = true;

        /// <summary>
        /// Number of times this item has been ordered (for analytics)
        /// </summary>
        [Column(TypeName = "INTEGER")]
        public int OrderCount { get; set; } = 0;

        /// <summary>
        /// Average rating for this menu item (1-5 scale)
        /// </summary>
        [Range(0.0, 5.0, ErrorMessage = "Rating must be between 0.0 and 5.0")]
        [Column(TypeName = "DECIMAL(2,1)")]
        public decimal? AverageRating { get; set; }

        /// <summary>
        /// Update the UpdatedAt timestamp
        /// </summary>
        public void UpdateTimestamp()
        {
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Increment the order count
        /// </summary>
        public void IncrementOrderCount()
        {
            OrderCount++;
            UpdateTimestamp();
        }
    }
}