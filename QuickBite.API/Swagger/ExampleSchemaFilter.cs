using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using QuickBite.API.Models.DTOs;

namespace QuickBite.API.Swagger
{
    /// <summary>
    /// Schema filter to add example values to Swagger documentation
    /// Enhances API documentation with realistic example data
    /// </summary>
    public class ExampleSchemaFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            // Add examples for DTOs
            if (context.Type == typeof(CreateMenuItemDto))
            {
                schema.Example = new OpenApiObject
                {
                    ["name"] = new OpenApiString("Classic Burger"),
                    ["description"] = new OpenApiString("Juicy beef patty with lettuce, tomato, cheese, and our special sauce"),
                    ["price"] = new OpenApiDouble(12.99),
                    ["category"] = new OpenApiString("Main Course"),
                    ["dietaryTag"] = new OpenApiString("High-Protein")
                };
            }
            else if (context.Type == typeof(UpdateMenuItemDto))
            {
                schema.Example = new OpenApiObject
                {
                    ["name"] = new OpenApiString("Premium Burger"),
                    ["description"] = new OpenApiString("Premium beef patty with gourmet toppings and artisan bun"),
                    ["price"] = new OpenApiDouble(15.99),
                    ["category"] = new OpenApiString("Main Course"),
                    ["dietaryTag"] = new OpenApiString("Premium"),
                    ["isAvailable"] = new OpenApiBoolean(true)
                };
            }
            else if (context.Type == typeof(MenuItemResponseDto))
            {
                schema.Example = new OpenApiObject
                {
                    ["id"] = new OpenApiInteger(1),
                    ["name"] = new OpenApiString("Classic Burger"),
                    ["description"] = new OpenApiString("Juicy beef patty with lettuce, tomato, cheese, and our special sauce"),
                    ["price"] = new OpenApiDouble(12.99),
                    ["category"] = new OpenApiString("Main Course"),
                    ["dietaryTag"] = new OpenApiString("High-Protein"),
                    ["createdAt"] = new OpenApiString("2025-09-20T06:30:39.238Z"),
                    ["updatedAt"] = new OpenApiString("2025-09-20T06:30:39.238Z")
                };
            }
            else if (context.Type == typeof(MenuItemQueryParameters))
            {
                schema.Example = new OpenApiObject
                {
                    ["page"] = new OpenApiInteger(1),
                    ["pageSize"] = new OpenApiInteger(10),
                    ["category"] = new OpenApiString("Main Course"),
                    ["dietaryTag"] = new OpenApiString("Vegetarian"),
                    ["isAvailable"] = new OpenApiBoolean(true),
                    ["minPrice"] = new OpenApiDouble(5.00),
                    ["maxPrice"] = new OpenApiDouble(25.00),
                    ["searchTerm"] = new OpenApiString("burger"),
                    ["sortBy"] = new OpenApiString("name"),
                    ["sortOrder"] = new OpenApiString("asc")
                };
            }
            else if (context.Type == typeof(PaginatedMenuItemsResponseDto))
            {
                schema.Example = new OpenApiObject
                {
                    ["items"] = new OpenApiArray
                    {
                        new OpenApiObject
                        {
                            ["id"] = new OpenApiInteger(1),
                            ["name"] = new OpenApiString("Classic Burger"),
                            ["price"] = new OpenApiDouble(12.99),
                            ["category"] = new OpenApiString("Main Course")
                        },
                        new OpenApiObject
                        {
                            ["id"] = new OpenApiInteger(2),
                            ["name"] = new OpenApiString("Caesar Salad"),
                            ["price"] = new OpenApiDouble(8.99),
                            ["category"] = new OpenApiString("Appetizer")
                        }
                    },
                    ["pageNumber"] = new OpenApiInteger(1),
                    ["pageSize"] = new OpenApiInteger(10),
                    ["totalItems"] = new OpenApiInteger(25),
                    ["totalPages"] = new OpenApiInteger(3),
                    ["hasNextPage"] = new OpenApiBoolean(true),
                    ["hasPreviousPage"] = new OpenApiBoolean(false)
                };
            }
            else if (context.Type == typeof(MenuItemStatsDto))
            {
                schema.Example = new OpenApiObject
                {
                    ["totalItems"] = new OpenApiInteger(45),
                    ["availableItems"] = new OpenApiInteger(38),
                    ["unavailableItems"] = new OpenApiInteger(7),
                    ["averagePrice"] = new OpenApiDouble(15.50),
                    ["highestPrice"] = new OpenApiDouble(29.99),
                    ["lowestPrice"] = new OpenApiDouble(4.99),
                    ["mostPopularItem"] = new OpenApiObject
                    {
                        ["id"] = new OpenApiInteger(5),
                        ["name"] = new OpenApiString("Classic Burger"),
                        ["orderCount"] = new OpenApiInteger(247)
                    },
                    ["categoryDistribution"] = new OpenApiObject
                    {
                        ["Appetizers"] = new OpenApiInteger(8),
                        ["Main Course"] = new OpenApiInteger(15),
                        ["Desserts"] = new OpenApiInteger(12),
                        ["Beverages"] = new OpenApiInteger(10)
                    },
                    ["averageRating"] = new OpenApiDouble(4.2),
                    ["totalOrders"] = new OpenApiInteger(1247)
                };
            }
        }
    }
}