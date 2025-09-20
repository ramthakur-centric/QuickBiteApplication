using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using QuickBite.API.Data;
using QuickBite.API.Repositories.Interfaces;
using QuickBite.API.Repositories;
using QuickBite.API.Services.Interfaces;
using QuickBite.API.Services;
using QuickBite.API.Swagger;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure Entity Framework with SQLite
builder.Services.AddDbContext<QuickBiteDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// Register Repository Layer (Data Access)
builder.Services.AddScoped<IMenuItemRepository, MenuItemRepository>();

// Register Service Layer (Business Logic)
builder.Services.AddScoped<IMenuItemService, MenuItemService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Basic API Information
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "QuickBite Food Menu Management API",
        Version = "v1.0.0",
        Description = @"
## QuickBite API - Restaurant Menu Management System

A comprehensive, secure, and well-documented RESTful API for managing restaurant menu items. 
Built with .NET 8, Entity Framework Core, and SQLite following Test-Driven Development (TDD) principles.

### Key Features
- **Complete CRUD Operations**: Create, Read, Update, and Delete menu items
- **Advanced Filtering & Search**: Filter by category, dietary tags, price range, and availability
- **Pagination Support**: Efficient handling of large menu datasets
- **Statistics & Analytics**: Comprehensive menu item statistics and insights
- **Input Validation**: Robust validation with detailed error responses
- **RESTful Design**: Following REST conventions and HTTP status codes

### Technology Stack
- **.NET 8 Web API**: Modern, high-performance web framework
- **Entity Framework Core**: Object-relational mapping with SQLite
- **AutoMapper**: Object-to-object mapping
- **Swagger/OpenAPI**: Interactive API documentation
- **xUnit Testing**: Comprehensive unit test coverage
",
        Contact = new OpenApiContact
        {
            Name = "QuickBite Development Team",
            Email = "support@quickbite.com"
        },
        License = new OpenApiLicense
        {
            Name = "MIT License"
        }
    });

    // Include XML documentation comments
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }

    // Custom schema IDs to avoid conflicts
    options.CustomSchemaIds(type => type.FullName?.Replace("+", "."));

    // Add example values for better documentation
    options.SchemaFilter<ExampleSchemaFilter>();
    
    // Add response headers documentation
    options.OperationFilter<ResponseHeadersOperationFilter>();
    
    // Group endpoints by tags
    options.TagActionsBy(api =>
    {
        var controllerName = api.ActionDescriptor.RouteValues["controller"];
        return new[] { controllerName ?? "Default" };
    });
});

// Add CORS support for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Enable static files for custom Swagger UI assets
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "QuickBite API v1.0.0");
        options.RoutePrefix = string.Empty; // Serve Swagger UI at root URL
        
        // Enhanced UI Configuration
        options.DocumentTitle = "QuickBite API Documentation";
        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
        options.DefaultModelsExpandDepth(2);
        options.DefaultModelExpandDepth(2);
        options.DisplayOperationId();
        options.DisplayRequestDuration();
        options.EnableDeepLinking();
        options.EnableFilter();
        options.ShowExtensions();
    });
    
    app.UseCors("DevelopmentPolicy");
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<QuickBiteDbContext>();
    try
    {
        context.Database.EnsureCreated();
        Console.WriteLine("Database initialized successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error initializing database: {ex.Message}");
        throw;
    }
}

Console.WriteLine("QuickBite API is starting...");
Console.WriteLine($"Environment: {app.Environment.EnvironmentName}");
Console.WriteLine($"Swagger UI: {(app.Environment.IsDevelopment() ? "Available at root URL" : "Disabled in production")}");

app.Run();