using Microsoft.AspNetCore.Mvc;
using QuickBite.API.Models.DTOs;
using QuickBite.API.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace QuickBite.API.Controllers
{
    /// <summary>
    /// Controller for managing restaurant menu items
    /// Provides RESTful API endpoints for CRUD operations on menu items
    /// Following SOLID principles and proper HTTP status code usage
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class MenuItemsController : ControllerBase
    {
        private readonly IMenuItemService _menuItemService;
        private readonly ILogger<MenuItemsController> _logger;

        /// <summary>
        /// Initializes a new instance of the MenuItemsController
        /// </summary>
        /// <param name="menuItemService">Service for menu item business logic</param>
        /// <param name="logger">Logger for tracking requests and errors</param>
        public MenuItemsController(
            IMenuItemService menuItemService,
            ILogger<MenuItemsController> logger)
        {
            _menuItemService = menuItemService ?? throw new ArgumentNullException(nameof(menuItemService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Retrieves a paginated list of menu items with optional filtering and sorting
        /// </summary>
        /// <param name="queryParameters">Query parameters for filtering, pagination, and sorting</param>
        /// <returns>Paginated list of menu items</returns>
        /// <response code="200">Returns the paginated list of menu items</response>
        /// <response code="400">Invalid query parameters provided</response>
        /// <response code="500">Internal server error</response>
        [HttpGet]
        [ProducesResponseType(typeof(PaginatedMenuItemsResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(PaginatedMenuItemsResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginatedMenuItemsResponseDto>> GetMenuItems(
            [FromQuery] MenuItemQueryParameters queryParameters)
        {
            try
            {
                _logger.LogInformation("Received request to get menu items with parameters: {@Parameters}", queryParameters);

                // Validate model state
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid query parameters provided: {@ModelState}", ModelState);
                    return BadRequest(ModelState);
                }

                var result = await _menuItemService.GetMenuItemsAsync(queryParameters);
                
                _logger.LogInformation("Successfully returned {Count} menu items out of {Total} total items", 
                    result.Items.Count(), result.TotalItems);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid arguments provided for get menu items request");
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Request",
                    Detail = ex.Message,
                    Status = StatusCodes.Status400BadRequest,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while getting menu items");
                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
        }

        /// <summary>
        /// Retrieves a specific menu item by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier of the menu item to retrieve. Must be a positive integer (1 or greater).</param>
        /// <returns>A complete menu item object containing all details including pricing, availability, and metadata</returns>
        /// <response code="200">Successfully returns the requested menu item with complete details:
        /// - Basic information: name, description, price, category
        /// - Availability: current availability status
        /// - Metadata: creation/update timestamps, order count, average rating
        /// - Dietary information: dietary tags and restrictions
        /// </response>
        /// <response code="400">Invalid ID provided. Common scenarios:
        /// - ID is zero or negative
        /// - ID is not a valid integer
        /// - Malformed request parameters
        /// </response>
        /// <response code="404">Menu item not found. This occurs when:
        /// - No menu item exists with the specified ID
        /// - Item may have been deleted
        /// - ID references a non-existent resource
        /// </response>
        /// <response code="500">Internal server error occurred during data retrieval</response>
        /// <remarks>
        /// This endpoint retrieves a single menu item using its primary key for optimal performance.
        /// 
        /// **URL Pattern:** `GET /api/menuitems/{id}`
        /// 
        /// **Example Requests:**
        /// - `GET /api/menuitems/1` - Get menu item with ID 1
        /// - `GET /api/menuitems/42` - Get menu item with ID 42
        /// 
        /// **Example Response (200 OK):**
        /// ```json
        /// {
        ///   "id": 1,
        ///   "name": "Classic Burger",
        ///   "description": "Juicy beef patty with lettuce, tomato, cheese, and special sauce",
        ///   "price": 12.99,
        ///   "category": "Main Course",
        ///   "dietaryTag": "High-Protein",
        ///   "isAvailable": true,
        ///   "createdAt": "2025-09-20T10:00:00Z",
        ///   "updatedAt": "2025-09-20T14:30:00Z",
        ///   "orderCount": 45,
        ///   "averageRating": 4.2
        /// }
        /// ```
        /// 
        /// **Performance Characteristics:**
        /// - Uses primary key lookup for fastest possible retrieval
        /// - Single database query with all related data
        /// - Response may be cached for frequently accessed items
        /// - Optimized for high-frequency read operations
        /// 
        /// **Security Notes:**
        /// - No authentication required for public menu viewing
        /// - Rate limiting may apply to prevent abuse
        /// - Only public menu information is returned
        /// 
        /// **Integration Notes:**
        /// - Suitable for menu display applications
        /// - Compatible with mobile and web clients
        /// - Supports content negotiation (JSON response)
        /// - RESTful resource identification via URI
        /// </remarks>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(MenuItemResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MenuItemResponseDto>> GetMenuItemById(
            [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "ID must be greater than 0")] int id)
        {
            try
            {
                _logger.LogInformation("Received request to get menu item with ID: {Id}", id);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid ID provided: {Id}", id);
                    return BadRequest(ModelState);
                }

                var menuItem = await _menuItemService.GetMenuItemByIdAsync(id);
                
                if (menuItem == null)
                {
                    _logger.LogWarning("Menu item not found with ID: {Id}", id);
                    return NotFound(new ProblemDetails
                    {
                        Title = "Menu Item Not Found",
                        Detail = $"Menu item with ID {id} was not found",
                        Status = StatusCodes.Status404NotFound,
                        Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                    });
                }

                _logger.LogInformation("Successfully returned menu item: {Name} (ID: {Id})", menuItem.Name, id);
                return Ok(menuItem);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument provided for get menu item by ID: {Id}", id);
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Request",
                    Detail = ex.Message,
                    Status = StatusCodes.Status400BadRequest,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while getting menu item with ID: {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
        }

        /// <summary>
        /// Creates a new menu item in the restaurant system
        /// </summary>
        /// <param name="createDto">The menu item creation data containing:
        /// - name: Unique identifier name for the menu item (required, 1-100 characters)
        /// - description: Detailed description of the item (optional, up to 500 characters)
        /// - price: Item price in decimal format (required, must be positive, max 2 decimal places)
        /// - category: Menu category classification (required, e.g., "Main Course", "Appetizer", "Dessert")
        /// - dietaryTag: Dietary restriction information (optional, must be from approved list)
        /// </param>
        /// <returns>The newly created menu item with system-generated ID and timestamps</returns>
        /// <response code="201">Menu item created successfully. Returns the created item with location header.</response>
        /// <response code="400">Invalid data provided. This includes:
        /// - Missing required fields (name, price, category)
        /// - Invalid data formats (negative price, oversized strings)
        /// - Invalid dietary tags (not in approved list)
        /// - Business rule violations (invalid category combinations)
        /// </response>
        /// <response code="409">Conflict occurred. Most commonly:
        /// - Menu item with the same name already exists
        /// - Duplicate content detected
        /// </response>
        /// <response code="500">Internal server error occurred during processing</response>
        /// <remarks>
        /// This endpoint creates a new menu item following REST conventions:
        /// 
        /// **Request Format:**
        /// ```json
        /// {
        ///   "name": "Classic Burger",
        ///   "description": "Juicy beef patty with lettuce, tomato, cheese, and special sauce",
        ///   "price": 12.99,
        ///   "category": "Main Course",
        ///   "dietaryTag": "High-Protein"
        /// }
        /// ```
        /// 
        /// **Valid Categories:** Main Course, Appetizer, Dessert, Salad, Pizza, Beverage, Side Dish
        /// 
        /// **Valid Dietary Tags:** Vegetarian, Vegan, Gluten-Free, Dairy-Free, Nut-Free, Low-Carb, Keto, Paleo, Halal, Kosher, Spicy, High-Protein
        /// 
        /// **Business Rules:**
        /// - Menu item names must be unique across the entire system
        /// - Prices must be between $0.01 and $999.99
        /// - Categories must be from the predefined restaurant menu categories
        /// - Dietary tags are optional but must be from the approved list if provided
        /// 
        /// **Automatic Fields:**
        /// - ID: System-generated unique identifier
        /// - CreatedAt/UpdatedAt: Set to current timestamp
        /// - IsAvailable: Defaults to true
        /// - OrderCount: Initialized to 0
        /// - AverageRating: Initially null
        /// 
        /// **Response Headers:**
        /// - Location: Contains the URI of the newly created resource
        /// - Content-Type: application/json
        /// 
        /// **Error Handling:**
        /// All validation errors return detailed information to help correct the request.
        /// </remarks>
        [HttpPost]
        [ProducesResponseType(typeof(MenuItemResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MenuItemResponseDto>> CreateMenuItem(
            [FromBody] CreateMenuItemDto createDto)
        {
            try
            {
                _logger.LogInformation("Received request to create menu item: {Name}", createDto?.Name);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid data provided for create menu item: {@ModelState}", ModelState);
                    return BadRequest(ModelState);
                }

                var createdMenuItem = await _menuItemService.CreateMenuItemAsync(createDto!);
                
                _logger.LogInformation("Successfully created menu item: {Name} with ID: {Id}", 
                    createdMenuItem.Name, createdMenuItem.Id);

                return CreatedAtAction(
                    nameof(GetMenuItemById),
                    new { id = createdMenuItem.Id },
                    createdMenuItem);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("already exists"))
            {
                _logger.LogWarning(ex, "Conflict occurred while creating menu item: {Name}", createDto?.Name);
                return Conflict(new ProblemDetails
                {
                    Title = "Menu Item Already Exists",
                    Detail = ex.Message,
                    Status = StatusCodes.Status409Conflict,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument provided for create menu item");
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Request",
                    Detail = ex.Message,
                    Status = StatusCodes.Status400BadRequest,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while creating menu item: {Name}", createDto?.Name);
                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
        }

        /// <summary>
        /// Updates an existing menu item
        /// </summary>
        /// <param name="id">The unique identifier of the menu item to update</param>
        /// <param name="updateDto">The updated menu item data</param>
        /// <returns>The updated menu item</returns>
        /// <response code="200">Menu item updated successfully</response>
        /// <response code="400">Invalid data provided or validation failed</response>
        /// <response code="404">Menu item not found</response>
        /// <response code="409">Menu item with the same name already exists</response>
        /// <response code="500">Internal server error</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(MenuItemResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MenuItemResponseDto>> UpdateMenuItem(
            [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "ID must be greater than 0")] int id,
            [FromBody] UpdateMenuItemDto updateDto)
        {
            try
            {
                _logger.LogInformation("Received request to update menu item with ID: {Id}", id);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid data provided for update menu item ID: {Id}, {@ModelState}", id, ModelState);
                    return BadRequest(ModelState);
                }

                var updatedMenuItem = await _menuItemService.UpdateMenuItemAsync(id, updateDto);
                
                if (updatedMenuItem == null)
                {
                    _logger.LogWarning("Menu item not found for update with ID: {Id}", id);
                    return NotFound(new ProblemDetails
                    {
                        Title = "Menu Item Not Found",
                        Detail = $"Menu item with ID {id} was not found",
                        Status = StatusCodes.Status404NotFound,
                        Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                    });
                }

                _logger.LogInformation("Successfully updated menu item: {Name} (ID: {Id})", updatedMenuItem.Name, id);
                return Ok(updatedMenuItem);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("already exists"))
            {
                _logger.LogWarning(ex, "Conflict occurred while updating menu item ID: {Id}", id);
                return Conflict(new ProblemDetails
                {
                    Title = "Menu Item Name Conflict",
                    Detail = ex.Message,
                    Status = StatusCodes.Status409Conflict,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument provided for update menu item ID: {Id}", id);
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Request",
                    Detail = ex.Message,
                    Status = StatusCodes.Status400BadRequest,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while updating menu item ID: {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
        }

        /// <summary>
        /// Deletes a menu item
        /// </summary>
        /// <param name="id">The unique identifier of the menu item to delete</param>
        /// <returns>No content on successful deletion</returns>
        /// <response code="204">Menu item deleted successfully</response>
        /// <response code="400">Invalid ID provided</response>
        /// <response code="404">Menu item not found</response>
        /// <response code="500">Internal server error</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMenuItem(
            [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "ID must be greater than 0")] int id)
        {
            try
            {
                _logger.LogInformation("Received request to delete menu item with ID: {Id}", id);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid ID provided for delete: {Id}", id);
                    return BadRequest(ModelState);
                }

                var deleted = await _menuItemService.DeleteMenuItemAsync(id);
                
                if (!deleted)
                {
                    _logger.LogWarning("Menu item not found for deletion with ID: {Id}", id);
                    return NotFound(new ProblemDetails
                    {
                        Title = "Menu Item Not Found",
                        Detail = $"Menu item with ID {id} was not found",
                        Status = StatusCodes.Status404NotFound,
                        Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                    });
                }

                _logger.LogInformation("Successfully deleted menu item with ID: {Id}", id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument provided for delete menu item ID: {Id}", id);
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Request",
                    Detail = ex.Message,
                    Status = StatusCodes.Status400BadRequest,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while deleting menu item ID: {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
        }

        /// <summary>
        /// Updates the availability status of a menu item
        /// </summary>
        /// <param name="id">The unique identifier of the menu item</param>
        /// <param name="isAvailable">The new availability status</param>
        /// <returns>No content on successful update</returns>
        /// <response code="204">Availability updated successfully</response>
        /// <response code="400">Invalid request data</response>
        /// <response code="404">Menu item not found</response>
        /// <response code="500">Internal server error</response>
        [HttpPatch("{id:int}/availability")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAvailability(
            [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "ID must be greater than 0")] int id,
            [FromBody] [Required] bool isAvailable)
        {
            try
            {
                _logger.LogInformation("Received request to update availability for menu item ID: {Id} to {IsAvailable}", id, isAvailable);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid data provided for update availability ID: {Id}", id);
                    return BadRequest(ModelState);
                }

                var updated = await _menuItemService.UpdateAvailabilityAsync(id, isAvailable);
                
                if (!updated)
                {
                    _logger.LogWarning("Menu item not found for availability update with ID: {Id}", id);
                    return NotFound(new ProblemDetails
                    {
                        Title = "Menu Item Not Found",
                        Detail = $"Menu item with ID {id} was not found",
                        Status = StatusCodes.Status404NotFound,
                        Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                    });
                }

                _logger.LogInformation("Successfully updated availability for menu item ID: {Id}", id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument provided for update availability ID: {Id}", id);
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Request",
                    Detail = ex.Message,
                    Status = StatusCodes.Status400BadRequest,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while updating availability for ID: {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
        }

        /// <summary>
        /// Retrieves comprehensive statistics about menu items
        /// </summary>
        /// <returns>Statistics and analytics data for menu items</returns>
        /// <response code="200">Returns menu item statistics</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(MenuItemStatsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MenuItemStatsDto>> GetMenuItemStats()
        {
            try
            {
                _logger.LogInformation("Received request to get menu item statistics");

                var stats = await _menuItemService.GetMenuItemStatsAsync();
                
                _logger.LogInformation("Successfully returned menu item statistics");
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while getting menu item statistics");
                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError,
                    Instance = HttpContext?.Request?.Path ?? "/api/menuitems"
                });
            }
        }
    }
}
