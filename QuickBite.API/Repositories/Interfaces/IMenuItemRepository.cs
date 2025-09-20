using QuickBite.API.Models;
using QuickBite.API.Models.DTOs;

namespace QuickBite.API.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface for MenuItem operations following Repository pattern
    /// Provides abstraction layer for data access operations
    /// </summary>
    public interface IMenuItemRepository
    {
        /// <summary>
        /// Retrieves a paginated list of menu items with optional filtering
        /// </summary>
        /// <param name="queryParameters">Query parameters for filtering, sorting, and pagination</param>
        /// <returns>Paginated result with menu items and metadata</returns>
        Task<PaginatedMenuItemsResponseDto> GetMenuItemsAsync(MenuItemQueryParameters queryParameters);

        /// <summary>
        /// Retrieves a specific menu item by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier of the menu item</param>
        /// <returns>The menu item if found, null otherwise</returns>
        Task<MenuItem?> GetMenuItemByIdAsync(int id);

        /// <summary>
        /// Creates a new menu item in the database
        /// </summary>
        /// <param name="menuItem">The menu item entity to create</param>
        /// <returns>The created menu item with generated ID</returns>
        Task<MenuItem> CreateMenuItemAsync(MenuItem menuItem);

        /// <summary>
        /// Updates an existing menu item in the database
        /// </summary>
        /// <param name="menuItem">The menu item entity with updated values</param>
        /// <returns>The updated menu item</returns>
        Task<MenuItem> UpdateMenuItemAsync(MenuItem menuItem);

        /// <summary>
        /// Deletes a menu item from the database
        /// </summary>
        /// <param name="id">The unique identifier of the menu item to delete</param>
        /// <returns>True if deleted successfully, false if item not found</returns>
        Task<bool> DeleteMenuItemAsync(int id);

        /// <summary>
        /// Checks if a menu item exists by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier to check</param>
        /// <returns>True if the menu item exists, false otherwise</returns>
        Task<bool> MenuItemExistsAsync(int id);

        /// <summary>
        /// Checks if a menu item name already exists (for unique constraint validation)
        /// </summary>
        /// <param name="name">The name to check</param>
        /// <param name="excludeId">Optional ID to exclude from the check (for updates)</param>
        /// <returns>True if the name exists, false otherwise</returns>
        Task<bool> MenuItemNameExistsAsync(string name, int? excludeId = null);

        /// <summary>
        /// Gets menu item statistics for analytics
        /// </summary>
        /// <returns>Statistics about menu items</returns>
        Task<MenuItemStatsDto> GetMenuItemStatsAsync();

        /// <summary>
        /// Updates the availability status of a menu item
        /// </summary>
        /// <param name="id">The unique identifier of the menu item</param>
        /// <param name="isAvailable">The new availability status</param>
        /// <returns>True if updated successfully, false if item not found</returns>
        Task<bool> UpdateAvailabilityAsync(int id, bool isAvailable);
    }
}