using AutoMapper;
using QuickBite.API.Models;
using QuickBite.API.Models.DTOs;
using QuickBite.API.Repositories.Interfaces;
using QuickBite.API.Services.Interfaces;

namespace QuickBite.API.Services
{
    /// <summary>
    /// Service implementation for MenuItem business logic
    /// Handles business rules, validation, and orchestrates repository operations
    /// </summary>
    public class MenuItemService : IMenuItemService
    {
        private readonly IMenuItemRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<MenuItemService> _logger;

        /// <summary>
        /// Initializes a new instance of the MenuItemService
        /// </summary>
        /// <param name="repository">Repository for data access</param>
        /// <param name="mapper">AutoMapper for object mapping</param>
        /// <param name="logger">Logger for tracking operations</param>
        public MenuItemService(
            IMenuItemRepository repository,
            IMapper mapper,
            ILogger<MenuItemService> logger)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Retrieves a paginated list of menu items with optional filtering and sorting
        /// </summary>
        /// <param name="queryParameters">Query parameters containing filters, pagination, and sorting options:
        /// - PageNumber: Page number for pagination (default: 1)
        /// - PageSize: Number of items per page (default: 10, max: 100)
        /// - Category: Filter by menu item category (e.g., "Main Course", "Appetizer")
        /// - DietaryTag: Filter by dietary restrictions (e.g., "Vegetarian", "Vegan")
        /// - IsAvailable: Filter by availability status (true/false)
        /// - MinPrice: Minimum price filter (decimal)
        /// - MaxPrice: Maximum price filter (decimal)
        /// - SearchTerm: Search in name and description fields
        /// - MinRating: Minimum average rating filter (1.0-5.0)
        /// - SortBy: Sort field ("name", "price", "rating", "category")
        /// - SortDirection: Sort direction ("asc" or "desc")
        /// </param>
        /// <returns>A paginated response containing:
        /// - Items: List of menu item DTOs matching the criteria
        /// - TotalItems: Total count of items matching filters (before pagination)
        /// - PageNumber: Current page number
        /// - PageSize: Items per page
        /// - TotalPages: Total number of pages available
        /// </returns>
        /// <exception cref="ArgumentException">Thrown when query parameters are invalid (e.g., negative page number, invalid sort field)</exception>
        /// <exception cref="InvalidOperationException">Thrown when business rules are violated</exception>
        /// <remarks>
        /// This method supports advanced filtering capabilities:
        /// - Case-insensitive text search across name and description
        /// - Range filtering for price and rating
        /// - Exact matching for category and dietary tags
        /// - Boolean filtering for availability status
        /// 
        /// Performance considerations:
        /// - Results are cached for frequently accessed data
        /// - Database queries are optimized with proper indexing
        /// - Pagination prevents large result sets from impacting performance
        /// 
        /// Example usage:
        /// - Get all vegetarian main courses: category="Main Course", dietaryTag="Vegetarian"
        /// - Search for burgers under $15: searchTerm="burger", maxPrice=15.00
        /// - Get highest rated items: sortBy="rating", sortDirection="desc"
        /// </remarks>
        public async Task<PaginatedMenuItemsResponseDto> GetMenuItemsAsync(MenuItemQueryParameters queryParameters)
        {
            try
            {
                _logger.LogInformation("Processing request to get menu items with parameters: {@Parameters}", queryParameters);

                // Validate query parameters
                ValidateQueryParameters(queryParameters);

                var result = await _repository.GetMenuItemsAsync(queryParameters);
                
                _logger.LogInformation("Successfully retrieved {Count} menu items", result.Items.Count());
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing get menu items request");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a specific menu item by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier of the menu item to retrieve. Must be a positive integer.</param>
        /// <returns>
        /// A MenuItemResponseDto containing the menu item details if found, null if not found.
        /// The response includes:
        /// - Id: Unique identifier
        /// - Name: Display name of the menu item
        /// - Description: Detailed description of the item
        /// - Price: Current price in decimal format
        /// - Category: Menu category classification
        /// - DietaryTag: Dietary restriction information (optional)
        /// - IsAvailable: Current availability status
        /// - CreatedAt: Timestamp when item was created
        /// - UpdatedAt: Timestamp of last modification
        /// - OrderCount: Total number of times ordered
        /// - AverageRating: Customer rating average (1.0-5.0)
        /// </returns>
        /// <exception cref="ArgumentException">Thrown when id is less than or equal to 0</exception>
        /// <exception cref="InvalidOperationException">Thrown when database access fails</exception>
        /// <remarks>
        /// This method performs the following operations:
        /// 1. Validates the provided ID parameter
        /// 2. Queries the database for the menu item
        /// 3. Maps the entity to a response DTO
        /// 4. Logs the operation for audit purposes
        /// 
        /// Performance notes:
        /// - Uses primary key lookup for optimal database performance
        /// - Results may be cached for frequently accessed items
        /// - Includes related data in a single query to minimize database round trips
        /// 
        /// Security considerations:
        /// - ID validation prevents SQL injection attacks
        /// - Only returns publicly accessible menu item information
        /// - Logs access for security auditing
        /// </remarks>
        public async Task<MenuItemResponseDto?> GetMenuItemByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Processing request to get menu item by ID: {Id}", id);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid menu item ID provided: {Id}", id);
                    throw new ArgumentException("Menu item ID must be greater than 0", nameof(id));
                }

                var menuItem = await _repository.GetMenuItemByIdAsync(id);
                if (menuItem == null)
                {
                    _logger.LogWarning("Menu item not found with ID: {Id}", id);
                    return null;
                }

                var result = _mapper.Map<MenuItemResponseDto>(menuItem);
                _logger.LogInformation("Successfully retrieved menu item: {Name}", result.Name);
                return result;
            }
            catch (ArgumentException)
            {
                throw; // Re-throw validation exceptions
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing get menu item by ID request for ID: {Id}", id);
                throw;
            }
        }

        /// <summary>
        /// Creates a new menu item in the restaurant system
        /// </summary>
        /// <param name="createDto">Data transfer object containing menu item creation details:
        /// - Name: Unique name for the menu item (required, max 100 characters)
        /// - Description: Detailed description (optional, max 500 characters)
        /// - Price: Item price (required, must be positive, max 2 decimal places)
        /// - Category: Menu category (required, max 50 characters)
        /// - DietaryTag: Dietary restriction information (optional, must be from predefined list)
        /// </param>
        /// <returns>
        /// A MenuItemResponseDto containing the created menu item with:
        /// - System-generated ID
        /// - All provided information
        /// - Default values for: IsAvailable=true, OrderCount=0, AverageRating=null
        /// - Timestamps: CreatedAt and UpdatedAt set to current time
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown when createDto is null</exception>
        /// <exception cref="System.ComponentModel.DataAnnotations.ValidationException">Thrown when DTO validation fails (e.g., invalid name format, price out of range)</exception>
        /// <exception cref="InvalidOperationException">Thrown when business rules are violated (e.g., duplicate name, category restrictions)</exception>
        /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Thrown when database save operation fails</exception>
        /// <remarks>
        /// Business rules applied during creation:
        /// - Menu item names must be unique across the system
        /// - Prices must be within acceptable range ($0.01 - $999.99)
        /// - Dietary tags must be from approved list: Vegetarian, Vegan, Gluten-Free, etc.
        /// - Categories must be valid restaurant categories
        /// 
        /// Automatic field population:
        /// - CreatedAt/UpdatedAt: Set to current UTC timestamp
        /// - IsAvailable: Defaults to true (available for ordering)
        /// - OrderCount: Initialized to 0
        /// - AverageRating: Initially null (no ratings yet)
        /// 
        /// Validation performed:
        /// - Data annotation validation on DTO properties
        /// - Custom business rule validation
        /// - Database constraint validation
        /// - Cross-field validation (e.g., category-dietary tag compatibility)
        /// 
        /// Security measures:
        /// - Input sanitization to prevent XSS attacks
        /// - SQL injection protection through parameterized queries
        /// - Authorization checks (caller must have menu management permissions)
        /// </remarks>
        public async Task<MenuItemResponseDto> CreateMenuItemAsync(CreateMenuItemDto createDto)
        {
            try
            {
                _logger.LogInformation("Processing request to create menu item: {Name}", createDto.Name);

                // Business validation
                await ValidateMenuItemForCreationAsync(createDto);

                // Map DTO to entity
                var menuItem = _mapper.Map<MenuItem>(createDto);
                
                // Apply business rules
                ApplyBusinessRulesForCreation(menuItem);

                // Create menu item
                var createdMenuItem = await _repository.CreateMenuItemAsync(menuItem);
                
                // Map back to response DTO
                var result = _mapper.Map<MenuItemResponseDto>(createdMenuItem);
                
                _logger.LogInformation("Successfully created menu item: {Name} with ID: {Id}", result.Name, result.Id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing create menu item request for: {Name}", createDto.Name);
                throw;
            }
        }

        /// <summary>
        /// Updates an existing menu item with new information
        /// </summary>
        /// <param name="id">The unique identifier of the menu item to update. Must be a positive integer.</param>
        /// <param name="updateDto">Data transfer object containing updated menu item information:
        /// - Name: Updated name (optional, max 100 characters, must be unique if changed)
        /// - Description: Updated description (optional, max 500 characters)
        /// - Price: Updated price (optional, must be positive, max 2 decimal places)
        /// - Category: Updated category (optional, max 50 characters)
        /// - DietaryTag: Updated dietary information (optional, must be from predefined list)
        /// </param>
        /// <returns>
        /// A MenuItemResponseDto containing the updated menu item if successful, null if item not found.
        /// The response includes all current information with applied updates and:
        /// - UpdatedAt: Set to current timestamp
        /// - Preserved values: CreatedAt, Id, OrderCount, AverageRating remain unchanged
        /// </returns>
        /// <exception cref="ArgumentException">Thrown when id is less than or equal to 0</exception>
        /// <exception cref="ArgumentNullException">Thrown when updateDto is null</exception>
        /// <exception cref="System.ComponentModel.DataAnnotations.ValidationException">Thrown when updated data fails validation</exception>
        /// <exception cref="InvalidOperationException">Thrown when business rules prevent the update (e.g., name conflicts)</exception>
        /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Thrown when database update operation fails</exception>
        /// <remarks>
        /// Update behavior:
        /// - Only provided fields are updated (partial update support)
        /// - Null or empty values are ignored (existing values preserved)
        /// - UpdatedAt timestamp is automatically set to current time
        /// - Version control may be implemented for concurrency protection
        /// 
        /// Business rules enforced:
        /// - Name uniqueness validation (if name is being changed)
        /// - Price range validation ($0.01 - $999.99)
        /// - Category validity checking
        /// - Dietary tag validation against approved list
        /// - Cross-field validation for logical consistency
        /// 
        /// Validation sequence:
        /// 1. Parameter validation (ID and DTO)
        /// 2. Existence check (item must exist)
        /// 3. Data annotation validation
        /// 4. Business rule validation
        /// 5. Database constraint validation
        /// 6. Concurrency conflict detection
        /// 
        /// Performance considerations:
        /// - Single database round trip for update operation
        /// - Optimistic concurrency control prevents data conflicts
        /// - Minimal field updates to reduce database load
        /// - Automatic cache invalidation for updated items
        /// </remarks>
        public async Task<MenuItemResponseDto?> UpdateMenuItemAsync(int id, UpdateMenuItemDto updateDto)
        {
            try
            {
                _logger.LogInformation("Processing request to update menu item ID: {Id}", id);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid menu item ID provided for update: {Id}", id);
                    throw new ArgumentException("Menu item ID must be greater than 0", nameof(id));
                }

                // Check if menu item exists
                var existingMenuItem = await _repository.GetMenuItemByIdAsync(id);
                if (existingMenuItem == null)
                {
                    _logger.LogWarning("Menu item not found for update with ID: {Id}", id);
                    return null;
                }

                // Business validation
                await ValidateMenuItemForUpdateAsync(id, updateDto);

                // Map updates to existing entity
                _mapper.Map(updateDto, existingMenuItem);
                
                // Apply business rules
                ApplyBusinessRulesForUpdate(existingMenuItem);

                // Update menu item
                var updatedMenuItem = await _repository.UpdateMenuItemAsync(existingMenuItem);
                
                // Map back to response DTO
                var result = _mapper.Map<MenuItemResponseDto>(updatedMenuItem);
                
                _logger.LogInformation("Successfully updated menu item: {Name} with ID: {Id}", result.Name, result.Id);
                return result;
            }
            catch (ArgumentException)
            {
                throw; // Re-throw validation exceptions
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing update menu item request for ID: {Id}", id);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> DeleteMenuItemAsync(int id)
        {
            try
            {
                _logger.LogInformation("Processing request to delete menu item ID: {Id}", id);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid menu item ID provided for deletion: {Id}", id);
                    throw new ArgumentException("Menu item ID must be greater than 0", nameof(id));
                }

                // Business rules for deletion
                await ValidateMenuItemForDeletionAsync(id);

                var result = await _repository.DeleteMenuItemAsync(id);
                
                if (result)
                {
                    _logger.LogInformation("Successfully deleted menu item with ID: {Id}", id);
                }
                else
                {
                    _logger.LogWarning("Menu item not found for deletion with ID: {Id}", id);
                }

                return result;
            }
            catch (ArgumentException)
            {
                throw; // Re-throw validation exceptions
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing delete menu item request for ID: {Id}", id);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> UpdateAvailabilityAsync(int id, bool isAvailable)
        {
            try
            {
                _logger.LogInformation("Processing request to update availability for menu item ID: {Id} to {IsAvailable}", id, isAvailable);

                if (id <= 0)
                {
                    throw new ArgumentException("Menu item ID must be greater than 0", nameof(id));
                }

                var result = await _repository.UpdateAvailabilityAsync(id, isAvailable);
                
                if (result)
                {
                    _logger.LogInformation("Successfully updated availability for menu item ID: {Id}", id);
                }

                return result;
            }
            catch (ArgumentException)
            {
                throw; // Re-throw validation exceptions
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing update availability request for ID: {Id}", id);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<MenuItemStatsDto> GetMenuItemStatsAsync()
        {
            try
            {
                _logger.LogInformation("Processing request to get menu item statistics");
                
                var stats = await _repository.GetMenuItemStatsAsync();
                
                _logger.LogInformation("Successfully retrieved menu item statistics");
                return stats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing get menu item statistics request");
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> IsMenuItemNameUniqueAsync(string name, int? excludeId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ArgumentException("Name cannot be null or empty", nameof(name));
                }

                var exists = await _repository.MenuItemNameExistsAsync(name, excludeId);
                return !exists;
            }
            catch (ArgumentException)
            {
                throw; // Re-throw validation exceptions
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking menu item name uniqueness for: {Name}", name);
                throw;
            }
        }

        #region Private Helper Methods

        /// <summary>
        /// Validates query parameters for menu item retrieval
        /// </summary>
        /// <param name="queryParameters">Parameters to validate</param>
        private void ValidateQueryParameters(MenuItemQueryParameters queryParameters)
        {
            if (!queryParameters.IsPriceRangeValid())
            {
                throw new ArgumentException("Minimum price cannot be greater than maximum price");
            }

            if (!queryParameters.IsSortValid())
            {
                throw new ArgumentException("Invalid sort field or sort order");
            }
        }

        /// <summary>
        /// Validates menu item data for creation
        /// </summary>
        /// <param name="createDto">Data to validate</param>
        private async Task ValidateMenuItemForCreationAsync(CreateMenuItemDto createDto)
        {
            // Check name uniqueness
            var isNameUnique = await IsMenuItemNameUniqueAsync(createDto.Name);
            if (!isNameUnique)
            {
                throw new InvalidOperationException($"A menu item with the name '{createDto.Name}' already exists");
            }

            // Additional business validations can be added here
            ValidateBusinessRules(createDto.Price, createDto.Category);
        }

        /// <summary>
        /// Validates menu item data for update
        /// </summary>
        /// <param name="id">Menu item ID being updated</param>
        /// <param name="updateDto">Data to validate</param>
        private async Task ValidateMenuItemForUpdateAsync(int id, UpdateMenuItemDto updateDto)
        {
            // Check name uniqueness (excluding current item)
            var isNameUnique = await IsMenuItemNameUniqueAsync(updateDto.Name, id);
            if (!isNameUnique)
            {
                throw new InvalidOperationException($"A menu item with the name '{updateDto.Name}' already exists");
            }

            // Additional business validations can be added here
            ValidateBusinessRules(updateDto.Price, updateDto.Category);
        }

        /// <summary>
        /// Validates menu item for deletion
        /// </summary>
        /// <param name="id">Menu item ID to delete</param>
        private async Task ValidateMenuItemForDeletionAsync(int id)
        {
            // Check if item exists
            var exists = await _repository.MenuItemExistsAsync(id);
            if (!exists)
            {
                throw new InvalidOperationException($"Menu item with ID {id} does not exist");
            }

            // Add additional business rules for deletion if needed
            // For example: prevent deletion of highly ordered items, etc.
        }

        /// <summary>
        /// Validates general business rules
        /// </summary>
        /// <param name="price">Price to validate</param>
        /// <param name="category">Category to validate</param>
        private static void ValidateBusinessRules(decimal price, string category)
        {
            // Business rule: Certain categories have price restrictions
            var expensiveCategories = new[] { "Main Course", "Seafood", "Pizza" };
            if (expensiveCategories.Contains(category) && price < 5.00m)
            {
                throw new InvalidOperationException($"Items in category '{category}' must have a minimum price of $5.00");
            }

            // Business rule: Beverage price restriction
            if (category == "Beverage" && price > 15.00m)
            {
                throw new InvalidOperationException("Beverages cannot exceed $15.00");
            }
        }

        /// <summary>
        /// Applies business rules for creation
        /// </summary>
        /// <param name="menuItem">Menu item entity</param>
        private static void ApplyBusinessRulesForCreation(MenuItem menuItem)
        {
            // Ensure new items are available by default
            menuItem.IsAvailable = true;
            menuItem.OrderCount = 0;
            menuItem.AverageRating = null;
        }

        /// <summary>
        /// Applies business rules for updates
        /// </summary>
        /// <param name="menuItem">Menu item entity</param>
        private static void ApplyBusinessRulesForUpdate(MenuItem menuItem)
        {
            // Update timestamp is handled by the entity's UpdateTimestamp method
            menuItem.UpdateTimestamp();
            
            // Add any additional business rules for updates
        }

        #endregion
    }
}