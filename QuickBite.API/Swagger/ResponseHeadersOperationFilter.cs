using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QuickBite.API.Swagger
{
    /// <summary>
    /// Operation filter to add response headers documentation to Swagger
    /// Provides information about response headers for better API documentation
    /// </summary>
    public class ResponseHeadersOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (operation.Responses == null)
                return;

            // Add common response headers for all operations
            foreach (var response in operation.Responses)
            {
                if (response.Value.Headers == null)
                    response.Value.Headers = new Dictionary<string, OpenApiHeader>();

                // Add standard response headers
                if (!response.Value.Headers.ContainsKey("X-Request-ID"))
                {
                    response.Value.Headers.Add("X-Request-ID", new OpenApiHeader
                    {
                        Description = "Unique identifier for the request",
                        Schema = new OpenApiSchema
                        {
                            Type = "string",
                            Format = "uuid"
                        }
                    });
                }

                if (!response.Value.Headers.ContainsKey("X-Response-Time"))
                {
                    response.Value.Headers.Add("X-Response-Time", new OpenApiHeader
                    {
                        Description = "Time taken to process the request in milliseconds",
                        Schema = new OpenApiSchema
                        {
                            Type = "string"
                        }
                    });
                }
            }

            // Add specific headers for successful GET operations with content
            if (context.MethodInfo.Name.StartsWith("Get") && operation.Responses.ContainsKey("200"))
            {
                var successResponse = operation.Responses["200"];
                if (successResponse.Headers == null)
                    successResponse.Headers = new Dictionary<string, OpenApiHeader>();

                successResponse.Headers["Cache-Control"] = new OpenApiHeader
                {
                    Description = "Caching directives for the response",
                    Schema = new OpenApiSchema
                    {
                        Type = "string",
                        Default = new Microsoft.OpenApi.Any.OpenApiString("no-cache")
                    }
                };

                successResponse.Headers["ETag"] = new OpenApiHeader
                {
                    Description = "Entity tag for caching and concurrency control",
                    Schema = new OpenApiSchema
                    {
                        Type = "string"
                    }
                };
            }

            // Add Location header for POST operations that create resources
            if (context.MethodInfo.Name.StartsWith("Create") && operation.Responses.ContainsKey("201"))
            {
                var createdResponse = operation.Responses["201"];
                if (createdResponse.Headers == null)
                    createdResponse.Headers = new Dictionary<string, OpenApiHeader>();

                createdResponse.Headers["Location"] = new OpenApiHeader
                {
                    Description = "URI of the newly created resource",
                    Schema = new OpenApiSchema
                    {
                        Type = "string",
                        Format = "uri"
                    }
                };
            }

            // Add rate limiting headers for future implementation
            foreach (var response in operation.Responses.Where(r => r.Key.StartsWith("2")))
            {
                if (response.Value.Headers == null)
                    response.Value.Headers = new Dictionary<string, OpenApiHeader>();

                response.Value.Headers["X-RateLimit-Limit"] = new OpenApiHeader
                {
                    Description = "Maximum number of requests allowed per time window",
                    Schema = new OpenApiSchema
                    {
                        Type = "integer",
                        Example = new Microsoft.OpenApi.Any.OpenApiInteger(1000)
                    }
                };

                response.Value.Headers["X-RateLimit-Remaining"] = new OpenApiHeader
                {
                    Description = "Number of requests remaining in the current time window",
                    Schema = new OpenApiSchema
                    {
                        Type = "integer",
                        Example = new Microsoft.OpenApi.Any.OpenApiInteger(995)
                    }
                };

                response.Value.Headers["X-RateLimit-Reset"] = new OpenApiHeader
                {
                    Description = "UTC timestamp when the rate limit window resets",
                    Schema = new OpenApiSchema
                    {
                        Type = "integer",
                        Format = "int64"
                    }
                };
            }
        }
    }
}