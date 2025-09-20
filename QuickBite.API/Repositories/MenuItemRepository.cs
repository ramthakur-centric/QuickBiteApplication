using Microsoft.EntityFrameworkCore;
using QuickBite.API.Data;
using QuickBite.API.Models;
using QuickBite.API.Models.DTOs;
using QuickBite.API.Repositories.Interfaces;
using AutoMapper;

namespace QuickBite.API.Repositories
{
    /// <summary>
    /// Repository implementation for MenuItem operations
    /// Handles all database operations for menu items following Repository pattern
    /// </summary>
    public class MenuItemRepository : IMenuItemRepository
    {
        private readonly QuickBiteDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<MenuItemRepository> _logger;

        /// <summary>
        /// Initializes a new instance of the MenuItemRepository
        /// </summary>
        /// <param name="context">Database context for data operations</param>
        /// <param name="mapper">AutoMapper for object transformations</param>
        /// <param name="logger">Logger for tracking operations and errors</param>
        public MenuItemRepository(QuickBiteDbContext context, IMapper mapper, ILogger<MenuItemRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc />
        public async Task<PaginatedMenuItemsResponseDto> GetMenuItemsAsync(MenuItemQueryParameters queryParameters)
        {
            try
            {
                _logger.LogInformation("Retrieving menu items with query parameters: {@QueryParameters}", queryParameters);

                var query = _context.MenuItems.AsQueryable();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(queryParameters.Category))
                {
                    query = query.Where(m => m.Category.ToLower() == queryParameters.Category.ToLower());
                }

                if (!string.IsNullOrWhiteSpace(queryParameters.DietaryTag))
                {
                    query = query.Where(m => m.DietaryTag != null && m.DietaryTag.ToLower() == queryParameters.DietaryTag.ToLower());
                }

                if (queryParameters.IsAvailable.HasValue)
                {
                    query = query.Where(m => m.IsAvailable == queryParameters.IsAvailable.Value);
                }

                if (queryParameters.MinPrice.HasValue)
                {
                    query = query.Where(m => m.Price >= queryParameters.MinPrice.Value);
                }

                if (queryParameters.MaxPrice.HasValue)
                {
                    query = query.Where(m => m.Price <= queryParameters.MaxPrice.Value);
                }

                if (!string.IsNullOrWhiteSpace(queryParameters.Search))
                {
                    query = query.Where(m => m.Name.ToLower().Contains(queryParameters.Search.ToLower()) ||
                                           (m.Description != null && m.Description.ToLower().Contains(queryParameters.Search.ToLower())));
                }

                if (queryParameters.MinRating.HasValue)
                {
                    query = query.Where(m => m.AverageRating >= queryParameters.MinRating.Value);
                }

                if (queryParameters.HasRating.HasValue && queryParameters.HasRating.Value)
                {
                    query = query.Where(m => m.AverageRating.HasValue);
                }

                // Apply sorting
                query = ApplySorting(query, queryParameters.SortBy, queryParameters.SortOrder);

                // Get total count before pagination
                var totalItems = await query.CountAsync();

                // Apply pagination
                var items = await query
                    .Skip(queryParameters.Offset)
                    .Take(queryParameters.PageSize)
                    .ToListAsync();

                var totalPages = (int)Math.Ceiling((double)totalItems / queryParameters.PageSize);

                var result = new PaginatedMenuItemsResponseDto
                {
                    Items = items.Select(MapToResponseDto),
                    PageNumber = queryParameters.Page,
                    PageSize = queryParameters.PageSize,
                    TotalItems = totalItems,
                    TotalPages = totalPages,
                    HasNextPage = queryParameters.Page < totalPages,
                    HasPreviousPage = queryParameters.Page > 1
                };

                _logger.LogInformation("Retrieved {ItemCount} menu items out of {TotalItems} total items", items.Count, totalItems);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving menu items with query parameters: {@QueryParameters}", queryParameters);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<MenuItem?> GetMenuItemByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Retrieving menu item with ID: {MenuItemId}", id);
                
                var menuItem = await _context.MenuItems
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (menuItem == null)
                {
                    _logger.LogWarning("Menu item with ID {MenuItemId} not found", id);
                }
                else
                {
                    _logger.LogInformation("Successfully retrieved menu item: {MenuItemName}", menuItem.Name);
                }

                return menuItem;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving menu item with ID: {MenuItemId}", id);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<MenuItem> CreateMenuItemAsync(MenuItem menuItem)
        {
            try
            {
                _logger.LogInformation("Creating new menu item: {MenuItemName}", menuItem.Name);

                menuItem.CreatedAt = DateTime.UtcNow;
                menuItem.UpdatedAt = DateTime.UtcNow;

                _context.MenuItems.Add(menuItem);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully created menu item with ID: {MenuItemId}", menuItem.Id);
                return menuItem;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating menu item: {MenuItemName}", menuItem.Name);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<MenuItem> UpdateMenuItemAsync(MenuItem menuItem)
        {
            try
            {
                _logger.LogInformation("Updating menu item with ID: {MenuItemId}", menuItem.Id);

                menuItem.UpdatedAt = DateTime.UtcNow;
                _context.MenuItems.Update(menuItem);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully updated menu item: {MenuItemName}", menuItem.Name);
                return menuItem;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating menu item with ID: {MenuItemId}", menuItem.Id);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> DeleteMenuItemAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting menu item with ID: {MenuItemId}", id);

                var menuItem = await _context.MenuItems.FindAsync(id);
                if (menuItem == null)
                {
                    _logger.LogWarning("Cannot delete menu item with ID {MenuItemId} - not found", id);
                    return false;
                }

                _context.MenuItems.Remove(menuItem);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully deleted menu item: {MenuItemName}", menuItem.Name);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting menu item with ID: {MenuItemId}", id);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> MenuItemExistsAsync(int id)
        {
            try
            {
                return await _context.MenuItems.AnyAsync(m => m.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if menu item exists with ID: {MenuItemId}", id);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> MenuItemNameExistsAsync(string name, int? excludeId = null)
        {
            try
            {
                var query = _context.MenuItems.Where(m => m.Name.ToLower() == name.ToLower());
                
                if (excludeId.HasValue)
                {
                    query = query.Where(m => m.Id != excludeId.Value);
                }

                return await query.AnyAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if menu item name exists: {MenuItemName}", name);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<MenuItemStatsDto> GetMenuItemStatsAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving menu item statistics");

                var stats = new MenuItemStatsDto();

                var allItems = await _context.MenuItems.ToListAsync();
                
                stats.TotalItems = allItems.Count;
                stats.AvailableItems = allItems.Count(m => m.IsAvailable);
                stats.UnavailableItems = allItems.Count(m => !m.IsAvailable);
                
                if (allItems.Any())
                {
                    stats.AveragePrice = allItems.Average(m => m.Price);
                    stats.HighestPrice = allItems.Max(m => m.Price);
                    stats.LowestPrice = allItems.Min(m => m.Price);
                    
                    // Find most popular item (highest order count)
                    var mostPopular = allItems.OrderByDescending(m => m.OrderCount).FirstOrDefault();
                    if (mostPopular != null)
                    {
                        stats.MostPopularItem = _mapper.Map<MenuItemResponseDto>(mostPopular);
                    }

                    var ratedItems = allItems.Where(m => m.AverageRating.HasValue).ToList();
                    if (ratedItems.Any())
                    {
                        stats.AverageRating = ratedItems.Average(m => m.AverageRating!.Value);
                    }
                    
                    stats.TotalOrders = allItems.Sum(m => m.OrderCount);
                }

                stats.CategoryDistribution = allItems
                    .GroupBy(m => m.Category)
                    .ToDictionary(g => g.Key, g => g.Count());

                _logger.LogInformation("Successfully retrieved menu item statistics");
                return stats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving menu item statistics");
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> UpdateAvailabilityAsync(int id, bool isAvailable)
        {
            try
            {
                _logger.LogInformation("Updating availability for menu item ID {MenuItemId} to {IsAvailable}", id, isAvailable);

                var menuItem = await _context.MenuItems.FindAsync(id);
                if (menuItem == null)
                {
                    _logger.LogWarning("Cannot update availability for menu item with ID {MenuItemId} - not found", id);
                    return false;
                }

                menuItem.IsAvailable = isAvailable;
                menuItem.UpdateTimestamp();
                
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully updated availability for menu item: {MenuItemName}", menuItem.Name);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating availability for menu item with ID: {MenuItemId}", id);
                throw;
            }
        }

        /// <summary>
        /// Applies sorting to the query based on sort field and order
        /// </summary>
        /// <param name="query">The query to sort</param>
        /// <param name="sortBy">Field to sort by</param>
        /// <param name="sortOrder">Sort direction (asc/desc)</param>
        /// <returns>Sorted query</returns>
        private static IQueryable<MenuItem> ApplySorting(IQueryable<MenuItem> query, string sortBy, string sortOrder)
        {
            var isDescending = sortOrder.ToLowerInvariant() == "desc";

            return sortBy.ToLowerInvariant() switch
            {
                "name" => isDescending ? query.OrderByDescending(m => m.Name) : query.OrderBy(m => m.Name),
                "price" => isDescending ? query.OrderByDescending(m => m.Price) : query.OrderBy(m => m.Price),
                "category" => isDescending ? query.OrderByDescending(m => m.Category) : query.OrderBy(m => m.Category),
                "rating" => isDescending ? query.OrderByDescending(m => m.AverageRating) : query.OrderBy(m => m.AverageRating),
                "ordercount" => isDescending ? query.OrderByDescending(m => m.OrderCount) : query.OrderBy(m => m.OrderCount),
                "createdat" => isDescending ? query.OrderByDescending(m => m.CreatedAt) : query.OrderBy(m => m.CreatedAt),
                "updatedat" => isDescending ? query.OrderByDescending(m => m.UpdatedAt) : query.OrderBy(m => m.UpdatedAt),
                _ => query.OrderBy(m => m.Name) // Default sorting
            };
        }

        /// <summary>
        /// Maps MenuItem entity to MenuItemResponseDto
        /// </summary>
        /// <param name="menuItem">The entity to map</param>
        /// <returns>Mapped DTO</returns>
        private static MenuItemResponseDto MapToResponseDto(MenuItem menuItem)
        {
            return new MenuItemResponseDto
            {
                Id = menuItem.Id,
                Name = menuItem.Name,
                Description = menuItem.Description,
                Price = menuItem.Price,
                Category = menuItem.Category,
                DietaryTag = menuItem.DietaryTag,
                CreatedAt = menuItem.CreatedAt,
                UpdatedAt = menuItem.UpdatedAt
            };
        }
    }
}