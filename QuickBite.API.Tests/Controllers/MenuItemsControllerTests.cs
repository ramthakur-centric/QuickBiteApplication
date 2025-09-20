using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using QuickBite.API.Controllers;
using QuickBite.API.Models.DTOs;
using QuickBite.API.Services.Interfaces;
using Xunit;

namespace QuickBite.API.Tests.Controllers
{
    /// <summary>
    /// Unit tests for MenuItemsController following TDD principles
    /// Tests are written first to fail, then minimal implementation is added
    /// </summary>
    public class MenuItemsControllerTests
    {
        private readonly Mock<IMenuItemService> _mockMenuItemService;
        private readonly Mock<ILogger<MenuItemsController>> _mockLogger;
        private readonly MenuItemsController _controller;

        public MenuItemsControllerTests()
        {
            _mockMenuItemService = new Mock<IMenuItemService>();
            _mockLogger = new Mock<ILogger<MenuItemsController>>();
            _controller = new MenuItemsController(_mockMenuItemService.Object, _mockLogger.Object);
        }

        /// <summary>
        /// TDD Test 1: Test CreateMenuItem endpoint - Should return saved MenuItem
        /// This test is written first and will FAIL initially
        /// Following the TDD RED-GREEN-REFACTOR cycle
        /// </summary>
        [Fact]
        public async Task testCreateMenuItem_ShouldReturnSavedMenuItem()
        {
            // Arrange
            var createDto = new CreateMenuItemDto
            {
                Name = "Classic Burger",
                Description = "Juicy beef patty with lettuce, tomato, and cheese",
                Price = 12.99m,
                Category = "Main Course",
                DietaryTag = null
            };

            var expectedResponse = new MenuItemResponseDto
            {
                Id = 1,
                Name = "Classic Burger",
                Description = "Juicy beef patty with lettuce, tomato, and cheese",
                Price = 12.99m,
                Category = "Main Course",
                DietaryTag = null,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Setup mock service to return the expected response
            _mockMenuItemService
                .Setup(s => s.CreateMenuItemAsync(It.IsAny<CreateMenuItemDto>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.CreateMenuItem(createDto);

            // Assert
            result.Should().NotBeNull();
            result.Result.Should().BeOfType<CreatedAtActionResult>();
            
            var createdResult = result.Result as CreatedAtActionResult;
            createdResult.Should().NotBeNull();
            createdResult!.StatusCode.Should().Be(201);
            
            var returnedItem = createdResult.Value as MenuItemResponseDto;
            returnedItem.Should().NotBeNull();
            returnedItem!.Id.Should().Be(expectedResponse.Id);
            returnedItem.Name.Should().Be(expectedResponse.Name);
            returnedItem.Price.Should().Be(expectedResponse.Price);
            returnedItem.Category.Should().Be(expectedResponse.Category);

            // Verify service was called once with correct parameters
            _mockMenuItemService.Verify(
                s => s.CreateMenuItemAsync(It.Is<CreateMenuItemDto>(dto => 
                    dto.Name == createDto.Name && 
                    dto.Price == createDto.Price)), 
                Times.Once);
        }

        /// <summary>
        /// TDD Test 2: Test GetAllMenuItems endpoint - Should return paginated list
        /// This test will also FAIL initially as part of TDD approach
        /// </summary>
        [Fact]
        public async Task testGetAllMenuItems_ShouldReturnPaginatedList()
        {
            // Arrange
            var queryParameters = new MenuItemQueryParameters
            {
                Page = 1,
                PageSize = 10,
                SortBy = "name",
                SortOrder = "asc"
            };

            var menuItems = new List<MenuItemResponseDto>
            {
                new MenuItemResponseDto
                {
                    Id = 1,
                    Name = "Classic Burger",
                    Price = 12.99m,
                    Category = "Main Course"
                },
                new MenuItemResponseDto
                {
                    Id = 2,
                    Name = "Caesar Salad",
                    Price = 8.99m,
                    Category = "Appetizer"
                }
            };

            var expectedResponse = new PaginatedMenuItemsResponseDto
            {
                Items = menuItems,
                PageNumber = 1,
                PageSize = 10,
                TotalItems = 2,
                TotalPages = 1,
                HasNextPage = false,
                HasPreviousPage = false
            };

            _mockMenuItemService
                .Setup(s => s.GetMenuItemsAsync(It.IsAny<MenuItemQueryParameters>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetMenuItems(queryParameters);

            // Assert
            result.Should().NotBeNull();
            result.Result.Should().BeOfType<OkObjectResult>();
            
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            
            var returnedData = okResult.Value as PaginatedMenuItemsResponseDto;
            returnedData.Should().NotBeNull();
            returnedData!.Items.Should().HaveCount(2);
            returnedData.TotalItems.Should().Be(2);
            returnedData.PageNumber.Should().Be(1);

            _mockMenuItemService.Verify(
                s => s.GetMenuItemsAsync(It.IsAny<MenuItemQueryParameters>()), 
                Times.Once);
        }

        /// <summary>
        /// TDD Test 3: Test GetMenuItemById endpoint - Success case
        /// Should return specific menu item when ID exists
        /// </summary>
        [Fact]
        public async Task testGetMenuItemById_ShouldReturnMenuItem_WhenIdExists()
        {
            // Arrange
            const int menuItemId = 1;
            var expectedMenuItem = new MenuItemResponseDto
            {
                Id = menuItemId,
                Name = "Classic Burger",
                Description = "Juicy beef patty with lettuce, tomato, and cheese",
                Price = 12.99m,
                Category = "Main Course"
            };

            _mockMenuItemService
                .Setup(s => s.GetMenuItemByIdAsync(menuItemId))
                .ReturnsAsync(expectedMenuItem);

            // Act
            var result = await _controller.GetMenuItemById(menuItemId);

            // Assert
            result.Should().NotBeNull();
            result.Result.Should().BeOfType<OkObjectResult>();
            
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            
            var returnedItem = okResult.Value as MenuItemResponseDto;
            returnedItem.Should().NotBeNull();
            returnedItem!.Id.Should().Be(menuItemId);
            returnedItem.Name.Should().Be(expectedMenuItem.Name);

            _mockMenuItemService.Verify(
                s => s.GetMenuItemByIdAsync(menuItemId), 
                Times.Once);
        }

        /// <summary>
        /// TDD Test 4: Test GetMenuItemById endpoint - Not found case
        /// Should return 404 when ID doesn't exist
        /// </summary>
        [Fact]
        public async Task testGetMenuItemById_ShouldReturnNotFound_WhenIdDoesNotExist()
        {
            // Arrange
            const int nonExistentId = 999;
            
            _mockMenuItemService
                .Setup(s => s.GetMenuItemByIdAsync(nonExistentId))
                .ReturnsAsync((MenuItemResponseDto?)null);

            // Act
            var result = await _controller.GetMenuItemById(nonExistentId);

            // Assert
            result.Should().NotBeNull();
            result.Result.Should().BeOfType<NotFoundObjectResult>();
            
            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult!.StatusCode.Should().Be(404);

            _mockMenuItemService.Verify(
                s => s.GetMenuItemByIdAsync(nonExistentId), 
                Times.Once);
        }

        /// <summary>
        /// TDD Test 5: Test UpdateMenuItem endpoint - Success case
        /// Should return updated menu item when update is successful
        /// </summary>
        [Fact]
        public async Task testUpdateMenuItem_ShouldReturnUpdatedMenuItem_WhenUpdateSuccessful()
        {
            // Arrange
            const int menuItemId = 1;
            var updateDto = new UpdateMenuItemDto
            {
                Name = "Premium Burger",
                Description = "Premium beef patty with gourmet toppings",
                Price = 15.99m,
                Category = "Main Course",
                DietaryTag = "High-Protein"
            };

            var expectedResponse = new MenuItemResponseDto
            {
                Id = menuItemId,
                Name = updateDto.Name,
                Description = updateDto.Description,
                Price = updateDto.Price,
                Category = updateDto.Category,
                DietaryTag = updateDto.DietaryTag,
                UpdatedAt = DateTime.UtcNow
            };

            _mockMenuItemService
                .Setup(s => s.UpdateMenuItemAsync(menuItemId, It.IsAny<UpdateMenuItemDto>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateMenuItem(menuItemId, updateDto);

            // Assert
            result.Should().NotBeNull();
            result.Result.Should().BeOfType<OkObjectResult>();
            
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            
            var returnedItem = okResult.Value as MenuItemResponseDto;
            returnedItem.Should().NotBeNull();
            returnedItem!.Id.Should().Be(menuItemId);
            returnedItem.Name.Should().Be(updateDto.Name);
            returnedItem.Price.Should().Be(updateDto.Price);

            _mockMenuItemService.Verify(
                s => s.UpdateMenuItemAsync(menuItemId, It.IsAny<UpdateMenuItemDto>()), 
                Times.Once);
        }

        /// <summary>
        /// TDD Test 6: Test UpdateMenuItem endpoint - Not found case
        /// Should return 404 when attempting to update non-existent item
        /// </summary>
        [Fact]
        public async Task testUpdateMenuItem_ShouldReturnNotFound_WhenMenuItemDoesNotExist()
        {
            // Arrange
            const int nonExistentId = 999;
            var updateDto = new UpdateMenuItemDto
            {
                Name = "Updated Name",
                Price = 10.99m
            };

            _mockMenuItemService
                .Setup(s => s.UpdateMenuItemAsync(nonExistentId, It.IsAny<UpdateMenuItemDto>()))
                .ReturnsAsync((MenuItemResponseDto?)null);

            // Act
            var result = await _controller.UpdateMenuItem(nonExistentId, updateDto);

            // Assert
            result.Should().NotBeNull();
            result.Result.Should().BeOfType<NotFoundObjectResult>();
            
            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult!.StatusCode.Should().Be(404);

            _mockMenuItemService.Verify(
                s => s.UpdateMenuItemAsync(nonExistentId, It.IsAny<UpdateMenuItemDto>()), 
                Times.Once);
        }

        /// <summary>
        /// TDD Test 7: Test DeleteMenuItem endpoint - Success case
        /// Should return 204 No Content when deletion is successful
        /// </summary>
        [Fact]
        public async Task testDeleteMenuItem_ShouldReturnNoContent_WhenDeletionSuccessful()
        {
            // Arrange
            const int menuItemId = 1;
            
            _mockMenuItemService
                .Setup(s => s.DeleteMenuItemAsync(menuItemId))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.DeleteMenuItem(menuItemId);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<NoContentResult>();
            
            var noContentResult = result as NoContentResult;
            noContentResult.Should().NotBeNull();
            noContentResult!.StatusCode.Should().Be(204);

            _mockMenuItemService.Verify(
                s => s.DeleteMenuItemAsync(menuItemId), 
                Times.Once);
        }

        /// <summary>
        /// TDD Test 8: Test DeleteMenuItem endpoint - Not found case
        /// Should return 404 when attempting to delete non-existent item
        /// </summary>
        [Fact]
        public async Task testDeleteMenuItem_ShouldReturnNotFound_WhenMenuItemDoesNotExist()
        {
            // Arrange
            const int nonExistentId = 999;
            
            _mockMenuItemService
                .Setup(s => s.DeleteMenuItemAsync(nonExistentId))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.DeleteMenuItem(nonExistentId);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<NotFoundObjectResult>();
            
            var notFoundResult = result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult!.StatusCode.Should().Be(404);

            _mockMenuItemService.Verify(
                s => s.DeleteMenuItemAsync(nonExistentId), 
                Times.Once);
        }

        /// <summary>
        /// TDD Test 9: Test CreateMenuItem endpoint - Validation failure
        /// Should return 400 Bad Request when model validation fails
        /// </summary>
        [Fact]
        public async Task testCreateMenuItem_ShouldReturnBadRequest_WhenModelValidationFails()
        {
            // Arrange
            var invalidCreateDto = new CreateMenuItemDto
            {
                Name = "", // Invalid: empty name
                Price = -1, // Invalid: negative price
                Category = ""
            };

            // Simulate model validation failure
            _controller.ModelState.AddModelError("Name", "Name is required");
            _controller.ModelState.AddModelError("Price", "Price must be greater than 0");

            // Act
            var result = await _controller.CreateMenuItem(invalidCreateDto);

            // Assert
            result.Should().NotBeNull();
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(400);

            // Verify service was never called due to validation failure
            _mockMenuItemService.Verify(
                s => s.CreateMenuItemAsync(It.IsAny<CreateMenuItemDto>()), 
                Times.Never);
        }

        #region Constructor Edge Cases

        /// <summary>
        /// Constructor Test 1: Should throw ArgumentNullException when service is null
        /// </summary>
        [Fact]
        public void Constructor_ShouldThrowArgumentNullException_WhenServiceIsNull()
        {
            // Arrange & Act & Assert
            var exception = Assert.Throws<ArgumentNullException>(() => 
                new MenuItemsController(null!, _mockLogger.Object));
            
            exception.ParamName.Should().Be("menuItemService");
        }

        /// <summary>
        /// Constructor Test 2: Should throw ArgumentNullException when logger is null
        /// </summary>
        [Fact]
        public void Constructor_ShouldThrowArgumentNullException_WhenLoggerIsNull()
        {
            // Arrange & Act & Assert
            var exception = Assert.Throws<ArgumentNullException>(() => 
                new MenuItemsController(_mockMenuItemService.Object, null!));
            
            exception.ParamName.Should().Be("logger");
        }

        #endregion

        #region Service Exception Handling Tests

        /// <summary>
        /// Exception Test 1: CreateMenuItem should return 409 when service throws InvalidOperationException for duplicate
        /// </summary>
        [Fact]
        public async Task CreateMenuItem_ShouldReturn409Conflict_WhenServiceThrowsInvalidOperationException()
        {
            // Arrange
            var createDto = new CreateMenuItemDto
            {
                Name = "Duplicate Burger",
                Price = 12.99m,
                Category = "Main Course"
            };

            _mockMenuItemService
                .Setup(s => s.CreateMenuItemAsync(It.IsAny<CreateMenuItemDto>()))
                .ThrowsAsync(new InvalidOperationException("Menu item with name 'Duplicate Burger' already exists"));

            // Act
            var result = await _controller.CreateMenuItem(createDto);

            // Assert
            result.Result.Should().BeOfType<ConflictObjectResult>();
            var conflictResult = result.Result as ConflictObjectResult;
            conflictResult!.StatusCode.Should().Be(409);
        }

        /// <summary>
        /// Exception Test 2: CreateMenuItem should return 400 when service throws ArgumentException
        /// </summary>
        [Fact]
        public async Task CreateMenuItem_ShouldReturn400BadRequest_WhenServiceThrowsArgumentException()
        {
            // Arrange
            var createDto = new CreateMenuItemDto
            {
                Name = "Invalid Item",
                Price = 12.99m,
                Category = "Main Course"
            };

            _mockMenuItemService
                .Setup(s => s.CreateMenuItemAsync(It.IsAny<CreateMenuItemDto>()))
                .ThrowsAsync(new ArgumentException("Invalid category provided"));

            // Act
            var result = await _controller.CreateMenuItem(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult!.StatusCode.Should().Be(400);
        }

        /// <summary>
        /// Exception Test 3: CreateMenuItem should return 500 when service throws generic exception
        /// </summary>
        [Fact]
        public async Task CreateMenuItem_ShouldReturn500InternalServerError_WhenServiceThrowsGenericException()
        {
            // Arrange
            var createDto = new CreateMenuItemDto
            {
                Name = "Test Item",
                Price = 12.99m,
                Category = "Main Course"
            };

            _mockMenuItemService
                .Setup(s => s.CreateMenuItemAsync(It.IsAny<CreateMenuItemDto>()))
                .ThrowsAsync(new Exception("Database connection failed"));

            // Act
            var result = await _controller.CreateMenuItem(createDto);

            // Assert
            result.Result.Should().BeOfType<ObjectResult>();
            var objectResult = result.Result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        /// <summary>
        /// Exception Test 4: GetMenuItems should return 400 when service throws ArgumentException
        /// </summary>
        [Fact]
        public async Task GetMenuItems_ShouldReturn400BadRequest_WhenServiceThrowsArgumentException()
        {
            // Arrange
            var queryParameters = new MenuItemQueryParameters { Page = -1 };

            _mockMenuItemService
                .Setup(s => s.GetMenuItemsAsync(It.IsAny<MenuItemQueryParameters>()))
                .ThrowsAsync(new ArgumentException("Invalid page number"));

            // Act
            var result = await _controller.GetMenuItems(queryParameters);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult!.StatusCode.Should().Be(400);
        }

        /// <summary>
        /// Exception Test 5: GetMenuItems should return 500 when service throws generic exception
        /// </summary>
        [Fact]
        public async Task GetMenuItems_ShouldReturn500InternalServerError_WhenServiceThrowsGenericException()
        {
            // Arrange
            var queryParameters = new MenuItemQueryParameters();

            _mockMenuItemService
                .Setup(s => s.GetMenuItemsAsync(It.IsAny<MenuItemQueryParameters>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetMenuItems(queryParameters);

            // Assert
            result.Result.Should().BeOfType<ObjectResult>();
            var objectResult = result.Result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        /// <summary>
        /// Exception Test 6: UpdateMenuItem should return 409 when service throws InvalidOperationException for duplicate
        /// </summary>
        [Fact]
        public async Task UpdateMenuItem_ShouldReturn409Conflict_WhenServiceThrowsInvalidOperationException()
        {
            // Arrange
            const int id = 1;
            var updateDto = new UpdateMenuItemDto { Name = "Duplicate Name" };

            _mockMenuItemService
                .Setup(s => s.UpdateMenuItemAsync(id, It.IsAny<UpdateMenuItemDto>()))
                .ThrowsAsync(new InvalidOperationException("Menu item with this name already exists"));

            // Act
            var result = await _controller.UpdateMenuItem(id, updateDto);

            // Assert
            result.Result.Should().BeOfType<ConflictObjectResult>();
            var conflictResult = result.Result as ConflictObjectResult;
            conflictResult!.StatusCode.Should().Be(409);
        }

        #endregion

        #region Parameter Validation Edge Cases

        /// <summary>
        /// Validation Test 1: GetMenuItemById should return 400 for zero ID
        /// </summary>
        [Fact]
        public async Task GetMenuItemById_ShouldReturnBadRequest_WhenIdIsZero()
        {
            // Arrange
            const int invalidId = 0;
            _controller.ModelState.AddModelError("id", "ID must be greater than 0");

            // Act
            var result = await _controller.GetMenuItemById(invalidId);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult!.StatusCode.Should().Be(400);

            // Verify service was never called
            _mockMenuItemService.Verify(s => s.GetMenuItemByIdAsync(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Validation Test 2: GetMenuItemById should return 400 for negative ID
        /// </summary>
        [Fact]
        public async Task GetMenuItemById_ShouldReturnBadRequest_WhenIdIsNegative()
        {
            // Arrange
            const int invalidId = -1;
            _controller.ModelState.AddModelError("id", "ID must be greater than 0");

            // Act
            var result = await _controller.GetMenuItemById(invalidId);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult!.StatusCode.Should().Be(400);

            // Verify service was never called
            _mockMenuItemService.Verify(s => s.GetMenuItemByIdAsync(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Validation Test 3: CreateMenuItem should handle null DTO
        /// </summary>
        [Fact]
        public async Task CreateMenuItem_ShouldReturnBadRequest_WhenDtoIsNull()
        {
            // Arrange
            CreateMenuItemDto? nullDto = null;
            _controller.ModelState.AddModelError("", "Request body cannot be null");

            // Act
            var result = await _controller.CreateMenuItem(nullDto!);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult!.StatusCode.Should().Be(400);

            // Verify service was never called
            _mockMenuItemService.Verify(s => s.CreateMenuItemAsync(It.IsAny<CreateMenuItemDto>()), Times.Never);
        }

        /// <summary>
        /// Validation Test 4: UpdateMenuItem should handle null DTO
        /// </summary>
        [Fact]
        public async Task UpdateMenuItem_ShouldReturnBadRequest_WhenDtoIsNull()
        {
            // Arrange
            const int id = 1;
            UpdateMenuItemDto? nullDto = null;
            _controller.ModelState.AddModelError("", "Request body cannot be null");

            // Act
            var result = await _controller.UpdateMenuItem(id, nullDto!);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult!.StatusCode.Should().Be(400);

            // Verify service was never called
            _mockMenuItemService.Verify(s => s.UpdateMenuItemAsync(It.IsAny<int>(), It.IsAny<UpdateMenuItemDto>()), Times.Never);
        }

        #endregion

        #region UpdateAvailability Tests

        /// <summary>
        /// UpdateAvailability Test 1: Should return 204 when update is successful
        /// </summary>
        [Fact]
        public async Task UpdateAvailability_ShouldReturnNoContent_WhenUpdateSuccessful()
        {
            // Arrange
            const int id = 1;
            const bool isAvailable = false;

            _mockMenuItemService
                .Setup(s => s.UpdateAvailabilityAsync(id, isAvailable))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.UpdateAvailability(id, isAvailable);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            var noContentResult = result as NoContentResult;
            noContentResult!.StatusCode.Should().Be(204);

            _mockMenuItemService.Verify(s => s.UpdateAvailabilityAsync(id, isAvailable), Times.Once);
        }

        /// <summary>
        /// UpdateAvailability Test 2: Should return 404 when menu item not found
        /// </summary>
        [Fact]
        public async Task UpdateAvailability_ShouldReturnNotFound_WhenMenuItemNotFound()
        {
            // Arrange
            const int id = 999;
            const bool isAvailable = true;

            _mockMenuItemService
                .Setup(s => s.UpdateAvailabilityAsync(id, isAvailable))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.UpdateAvailability(id, isAvailable);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
            var notFoundResult = result as NotFoundObjectResult;
            notFoundResult!.StatusCode.Should().Be(404);

            _mockMenuItemService.Verify(s => s.UpdateAvailabilityAsync(id, isAvailable), Times.Once);
        }

        /// <summary>
        /// UpdateAvailability Test 3: Should return 400 for invalid ID
        /// </summary>
        [Fact]
        public async Task UpdateAvailability_ShouldReturnBadRequest_WhenIdIsInvalid()
        {
            // Arrange
            const int invalidId = 0;
            const bool isAvailable = true;
            _controller.ModelState.AddModelError("id", "ID must be greater than 0");

            // Act
            var result = await _controller.UpdateAvailability(invalidId, isAvailable);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult!.StatusCode.Should().Be(400);

            _mockMenuItemService.Verify(s => s.UpdateAvailabilityAsync(It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// UpdateAvailability Test 4: Should return 500 when service throws exception
        /// </summary>
        [Fact]
        public async Task UpdateAvailability_ShouldReturn500InternalServerError_WhenServiceThrowsException()
        {
            // Arrange
            const int id = 1;
            const bool isAvailable = true;

            _mockMenuItemService
                .Setup(s => s.UpdateAvailabilityAsync(id, isAvailable))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.UpdateAvailability(id, isAvailable);

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        #endregion

        #region Statistics Endpoint Tests

        /// <summary>
        /// Statistics Test 1: Should return statistics when service succeeds
        /// </summary>
        [Fact]
        public async Task GetMenuItemStats_ShouldReturnStats_WhenServiceSucceeds()
        {
            // Arrange
            var expectedStats = new MenuItemStatsDto
            {
                TotalItems = 10,
                AvailableItems = 8,
                UnavailableItems = 2,
                AveragePrice = 15.99m,
                HighestPrice = 29.99m,
                LowestPrice = 5.99m,
                TotalOrders = 150,
                AverageRating = 4.2m,
                CategoryDistribution = new Dictionary<string, int>
                {
                    { "Main Course", 5 },
                    { "Appetizer", 3 },
                    { "Dessert", 2 }
                }
            };

            _mockMenuItemService
                .Setup(s => s.GetMenuItemStatsAsync())
                .ReturnsAsync(expectedStats);

            // Act
            var result = await _controller.GetMenuItemStats();

            // Assert
            result.Should().NotBeNull();
            result.Result.Should().BeOfType<OkObjectResult>();
            
            var okResult = result.Result as OkObjectResult;
            okResult!.StatusCode.Should().Be(200);
            
            var returnedStats = okResult.Value as MenuItemStatsDto;
            returnedStats.Should().NotBeNull();
            returnedStats!.TotalItems.Should().Be(expectedStats.TotalItems);
            returnedStats.AveragePrice.Should().Be(expectedStats.AveragePrice);

            _mockMenuItemService.Verify(s => s.GetMenuItemStatsAsync(), Times.Once);
        }

        /// <summary>
        /// Statistics Test 2: Should return 500 when service throws exception
        /// </summary>
        [Fact]
        public async Task GetMenuItemStats_ShouldReturn500InternalServerError_WhenServiceThrowsException()
        {
            // Arrange
            _mockMenuItemService
                .Setup(s => s.GetMenuItemStatsAsync())
                .ThrowsAsync(new Exception("Database connection failed"));

            // Act
            var result = await _controller.GetMenuItemStats();

            // Assert
            result.Result.Should().BeOfType<ObjectResult>();
            var objectResult = result.Result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        #endregion

        #region Boundary Value Tests

        /// <summary>
        /// Boundary Test 1: GetMenuItemById should work with maximum integer value (edge case)
        /// </summary>
        [Fact]
        public async Task GetMenuItemById_ShouldHandleMaxIntValue()
        {
            // Arrange
            const int maxId = int.MaxValue;

            _mockMenuItemService
                .Setup(s => s.GetMenuItemByIdAsync(maxId))
                .ReturnsAsync((MenuItemResponseDto?)null);

            // Act
            var result = await _controller.GetMenuItemById(maxId);

            // Assert
            result.Result.Should().BeOfType<NotFoundObjectResult>();
            _mockMenuItemService.Verify(s => s.GetMenuItemByIdAsync(maxId), Times.Once);
        }

        /// <summary>
        /// Boundary Test 2: GetMenuItems should handle edge case query parameters
        /// </summary>
        [Fact]
        public async Task GetMenuItems_ShouldHandleEdgeCaseQueryParameters()
        {
            // Arrange
            var edgeCaseParams = new MenuItemQueryParameters
            {
                Page = 1,
                PageSize = 100, // Maximum allowed
                MinPrice = 0.01m, // Minimum price
                MaxPrice = 999.99m, // Maximum price
                Search = new string('a', 100) // Maximum search length
            };

            var expectedResponse = new PaginatedMenuItemsResponseDto
            {
                Items = new List<MenuItemResponseDto>(),
                PageNumber = 1,
                PageSize = 100,
                TotalItems = 0,
                TotalPages = 0,
                HasNextPage = false,
                HasPreviousPage = false
            };

            _mockMenuItemService
                .Setup(s => s.GetMenuItemsAsync(It.IsAny<MenuItemQueryParameters>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetMenuItems(edgeCaseParams);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockMenuItemService.Verify(s => s.GetMenuItemsAsync(It.IsAny<MenuItemQueryParameters>()), Times.Once);
        }

        /// <summary>
        /// Boundary Test 3: CreateMenuItem should handle maximum allowed price
        /// </summary>
        [Fact]
        public async Task CreateMenuItem_ShouldHandleMaximumPrice()
        {
            // Arrange
            var createDto = new CreateMenuItemDto
            {
                Name = "Premium Item",
                Price = 999.99m, // Maximum allowed price
                Category = "Main Course"
            };

            var expectedResponse = new MenuItemResponseDto
            {
                Id = 1,
                Name = createDto.Name,
                Price = createDto.Price,
                Category = createDto.Category,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _mockMenuItemService
                .Setup(s => s.CreateMenuItemAsync(It.IsAny<CreateMenuItemDto>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.CreateMenuItem(createDto);

            // Assert
            result.Result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = result.Result as CreatedAtActionResult;
            var returnedItem = createdResult!.Value as MenuItemResponseDto;
            returnedItem!.Price.Should().Be(999.99m);
        }

        #endregion
    }
}