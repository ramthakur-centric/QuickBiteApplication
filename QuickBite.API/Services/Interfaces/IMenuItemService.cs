using QuickBite.API.Models;
using QuickBite.API.Models.DTOs;

namespace QuickBite.API.Services.Interfaces
{
    /// <summary>
    /// Service interface for MenuItem business logic
    /// Provides high-level operations and business rules for menu items
    /// </summary>
    public interface IMenuItemService
    {
        /// <summary>
        /// Retrieves a paginated list of menu items with business logic applied
        /// </summary>
        /// <param name="queryParameters">Query parameters for filtering and pagination</param>
        /// <returns>Paginated menu items response</returns>
        Task<PaginatedMenuItemsResponseDto> GetMenuItemsAsync(MenuItemQueryParameters queryParameters);

        /// <summary>
        /// Retrieves a specific menu item by ID
        /// </summary>
        /// <param name="id">Menu item identifier</param>
        /// <returns>Menu item response DTO or null if not found</returns>
        Task<MenuItemResponseDto?> GetMenuItemByIdAsync(int id);

        /// <summary>
        /// Creates a new menu item with business validation
        /// </summary>
        /// <param name="createDto">Menu item creation data</param>
        /// <returns>Created menu item response DTO</returns>
        Task<MenuItemResponseDto> CreateMenuItemAsync(CreateMenuItemDto createDto);

        /// <summary>
        /// Updates an existing menu item with business validation
        /// </summary>
        /// <param name="id">Menu item identifier</param>
        /// <param name="updateDto">Menu item update data</param>
        /// <returns>Updated menu item response DTO or null if not found</returns>
        Task<MenuItemResponseDto?> UpdateMenuItemAsync(int id, UpdateMenuItemDto updateDto);

        /// <summary>
        /// Deletes a menu item
        /// </summary>
        /// <param name="id">Menu item identifier</param>
        /// <returns>True if deleted successfully, false if not found</returns>
        Task<bool> DeleteMenuItemAsync(int id);

        /// <summary>
        /// Updates the availability status of a menu item
        /// </summary>
        /// <param name="id">Menu item identifier</param>
        /// <param name="isAvailable">New availability status</param>
        /// <returns>True if updated successfully, false if not found</returns>
        Task<bool> UpdateAvailabilityAsync(int id, bool isAvailable);

        /// <summary>
        /// Gets comprehensive statistics about menu items
        /// </summary>
        /// <returns>Menu item statistics</returns>
        Task<MenuItemStatsDto> GetMenuItemStatsAsync();

        /// <summary>
        /// Validates if a menu item name is unique
        /// </summary>
        /// <param name="name">Name to validate</param>
        /// <param name="excludeId">ID to exclude from validation (for updates)</param>
        /// <returns>True if name is unique, false otherwise</returns>
        Task<bool> IsMenuItemNameUniqueAsync(string name, int? excludeId = null);
    }
}