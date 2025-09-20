# QuickBite API 🍔

A comprehensive REST API for restaurant menu management built with .NET 8, following Test-Driven Development (TDD) principles and SOLID design patterns.

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Prerequisites](#prerequisites)
- [Installation & Setup](#installation--setup)
- [Building the Project](#building-the-project)
- [Running the Application](#running-the-application)
- [Testing](#testing)
- [API Documentation](#api-documentation)
- [Database Management](#database-management)
- [Project Structure](#project-structure)
- [Development Guidelines](#development-guidelines)
- [Troubleshooting](#troubleshooting)
- [Contributing](#contributing)

## 🌟 Overview

QuickBite API is a robust menu management system designed for restaurants and food service establishments. It provides comprehensive CRUD operations for menu items with advanced filtering, pagination, and validation capabilities.

### Key Highlights
- **Test-Driven Development**: Built using TDD methodology with comprehensive unit test coverage
- **Clean Architecture**: Implements SOLID principles with clear separation of concerns
- **RESTful Design**: Follows REST API conventions with proper HTTP status codes
- **Comprehensive Validation**: Multi-layer validation with business rules enforcement
- **Interactive Documentation**: Swagger/OpenAPI integration for easy API exploration

## ✨ Features

- **Menu Item Management**: Complete CRUD operations for restaurant menu items
- **Advanced Filtering**: Search by category, dietary tags, price range, ratings, and availability
- **Pagination**: Efficient handling of large datasets with configurable page sizes
- **Dietary Information**: Support for various dietary restrictions and preferences
- **Data Validation**: Comprehensive input validation with detailed error messages
- **Audit Logging**: Complete request/response logging for debugging and monitoring
- **Database Migrations**: Entity Framework Core migrations for schema management

## 🛠 Technology Stack

- **Framework**: .NET 8 Web API
- **Database**: SQLite (development) / SQL Server (production ready)
- **ORM**: Entity Framework Core 8.0
- **Testing**: xUnit, Moq, FluentAssertions
- **Documentation**: Swagger/OpenAPI (Swashbuckle)
- **Mapping**: AutoMapper
- **Logging**: Built-in .NET logging with Serilog support

## 📋 Prerequisites

Before setting up the project, ensure you have the following installed:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (version 8.0 or later)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/) for version control
- [Postman](https://www.postman.com/) or similar API testing tool (optional)

### Verify Installation

```powershell
# Check .NET version
dotnet --version
# Should output: 8.0.x or later

# Check .NET SDK info
dotnet --info
```

## 🚀 Installation & Setup

### 1. Clone the Repository

```powershell
git clone https://github.com/your-username/quickbite-api.git
cd quickbite-api
```

### 2. Restore Dependencies

```powershell
# Restore all project dependencies
dotnet restore

# Restore for specific projects
dotnet restore QuickBite.API/QuickBite.API.csproj
dotnet restore QuickBite.API.Tests/QuickBite.API.Tests.csproj
```

### 3. Database Setup

```powershell
# Navigate to the API project directory
cd QuickBite.API

# Create initial migration (if not exists)
dotnet ef migrations add InitialCreate

# Update database with migrations
dotnet ef database update
```

## 🔨 Building the Project

### Build All Projects

```powershell
# Build entire solution
dotnet build

# Build with specific configuration
dotnet build --configuration Release
dotnet build --configuration Debug
```

### Build Individual Projects

```powershell
# Build API project only
dotnet build QuickBite.API/QuickBite.API.csproj

# Build test project only
dotnet build QuickBite.API.Tests/QuickBite.API.Tests.csproj
```

### Clean and Rebuild

```powershell
# Clean build artifacts
dotnet clean

# Clean and rebuild
dotnet clean && dotnet build
```

## 🏃 Running the Application

### Development Mode

```powershell
# Method 1: Run from project directory
cd QuickBite.API
dotnet run

# Method 2: Run with explicit project path
dotnet run --project QuickBite.API/QuickBite.API.csproj

# Method 3: Run with custom URLs
dotnet run --project QuickBite.API/QuickBite.API.csproj --urls "http://localhost:5000;https://localhost:7000"
```

### Production Mode

```powershell
# Build for production
dotnet build --configuration Release

# Run in production mode
dotnet run --configuration Release --project QuickBite.API/QuickBite.API.csproj
```

### Application URLs

Once running, the application will be available at:
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:7000 (if configured)
- **Swagger UI**: http://localhost:5000 (root URL)

## 🧪 Testing

### Run All Tests

```powershell
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity normal

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Run Specific Tests

```powershell
# Run tests from specific project
dotnet test QuickBite.API.Tests/QuickBite.API.Tests.csproj

# Run specific test class
dotnet test --filter "ClassName=MenuItemsControllerTests"

# Run specific test method
dotnet test --filter "MethodName=testCreateMenuItem_ShouldReturnSavedMenuItem"

# Run tests by category
dotnet test --filter "Category=Integration"
```

### Test Categories

The project includes comprehensive test coverage:

- **Unit Tests**: Individual component testing
- **Integration Tests**: End-to-end API testing
- **Repository Tests**: Data access layer testing
- **Service Tests**: Business logic testing
- **Controller Tests**: HTTP endpoint testing

### Test Results

Test results include:
- ✅ **9 Controller Tests**: Complete CRUD operation coverage
- ✅ **Service Layer Tests**: Business logic validation
- ✅ **Repository Tests**: Data access verification
- ✅ **Validation Tests**: Input validation scenarios

## 📖 API Documentation

### Swagger/OpenAPI

The API includes interactive Swagger documentation:

- **URL**: http://localhost:5000
- **Features**: Interactive testing, request/response examples, schema definitions
- **Authentication**: None required for development

### Available Endpoints

#### Menu Items

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/menuitems` | Get paginated menu items with filtering |
| `GET` | `/api/menuitems/{id}` | Get specific menu item by ID |
| `POST` | `/api/menuitems` | Create new menu item |
| `PUT` | `/api/menuitems/{id}` | Update existing menu item |
| `DELETE` | `/api/menuitems/{id}` | Delete menu item |
| `PATCH` | `/api/menuitems/{id}/availability` | Toggle availability |
| `GET` | `/api/menuitems/statistics` | Get menu statistics |

### Request Examples

#### Create Menu Item

```json
POST /api/menuitems
Content-Type: application/json

{
  "name": "Classic Burger",
  "description": "Juicy beef patty with lettuce, tomato, cheese, and special sauce",
  "price": 12.99,
  "category": "Main Course",
  "dietaryTag": "High-Protein"
}
```

#### Filter Menu Items

```
GET /api/menuitems?category=Main Course&dietaryTag=Vegetarian&minPrice=5.00&maxPrice=20.00&pageSize=10&pageNumber=1
```

### Response Formats

All responses follow consistent formatting:

- **Success**: HTTP 200/201 with data
- **Validation Error**: HTTP 400 with error details
- **Not Found**: HTTP 404 with problem details
- **Server Error**: HTTP 500 with error information

## 🗄 Database Management

### Entity Framework Migrations

```powershell
# Add new migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Rollback to specific migration
dotnet ef database update PreviousMigrationName

# Remove last migration (if not applied)
dotnet ef migrations remove

# Generate SQL script
dotnet ef migrations script
```

### Database Schema

The database includes:
- **MenuItems**: Core menu item data
- **Indexes**: Optimized for filtering and searching
- **Constraints**: Data integrity enforcement
- **Seed Data**: Sample menu items for development

### Sample Data

The database is pre-populated with sample menu items:
- Classic Burger
- Caesar Salad  
- Vegan Buddha Bowl
- Gluten-Free Pizza
- Spicy Thai Curry

## 📁 Project Structure

```
QuickBite.API/
├── Controllers/           # API controllers
│   └── MenuItemsController.cs
├── Services/             # Business logic layer
│   ├── Interfaces/
│   └── MenuItemService.cs
├── Repositories/         # Data access layer
│   ├── Interfaces/
│   └── MenuItemRepository.cs
├── Models/              # Data models and DTOs
│   ├── DTOs/
│   └── MenuItem.cs
├── Data/                # Database context
│   └── QuickBiteDbContext.cs
├── Attributes/          # Custom validation attributes
├── Swagger/             # API documentation enhancements
├── Migrations/          # EF Core migrations
└── Properties/          # Application settings

QuickBite.API.Tests/
├── Controllers/         # Controller unit tests
├── Services/           # Service layer tests
├── Repositories/       # Repository tests
└── Helpers/           # Test utilities
```

## 📝 Development Guidelines

### Code Standards

- **Naming**: PascalCase for classes, camelCase for variables
- **Documentation**: XML comments for all public methods
- **Testing**: Minimum 80% code coverage requirement
- **Validation**: Comprehensive input validation at all layers

### Git Workflow

```powershell
# Create feature branch
git checkout -b feature/new-endpoint

# Commit changes
git add .
git commit -m "Add new endpoint for menu statistics"

# Push branch
git push origin feature/new-endpoint
```

### Environment Variables

Configure the following for different environments:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=quickbite-dev.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

## 🚨 Troubleshooting

### Common Issues

#### 1. Port Already in Use

```powershell
# Kill process using port 5000
netstat -ano | findstr :5000
taskkill /PID <process-id> /F

# Run on different port
dotnet run --urls "http://localhost:5001"
```

#### 2. Database Connection Issues

```powershell
# Reset database
dotnet ef database drop
dotnet ef database update
```

#### 3. Missing Dependencies

```powershell
# Clean and restore
dotnet clean
dotnet restore
dotnet build
```

#### 4. Test Failures

```powershell
# Run specific failing test with details
dotnet test --filter "TestMethodName" --verbosity diagnostic
```

### Performance Issues

- **Large Datasets**: Use pagination and filtering
- **Slow Queries**: Check database indexes
- **Memory Usage**: Monitor with performance counters

### Validation Errors

Common validation scenarios:
- **Name Length**: Maximum 100 characters
- **Price Range**: $0.01 - $999.99
- **Valid Categories**: Main Course, Appetizer, Dessert, etc.
- **Dietary Tags**: Must be from approved list

## 🤝 Contributing

### Pull Request Process

1. Fork the repository
2. Create a feature branch
3. Write tests for new functionality
4. Ensure all tests pass
5. Update documentation
6. Submit pull request

### Code Review Checklist

- [ ] All tests passing
- [ ] Code coverage maintained
- [ ] Documentation updated
- [ ] No breaking changes
- [ ] Performance impact assessed

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 📞 Support

For support and questions:
- **Issues**: Create a GitHub issue
- **Documentation**: Check Swagger UI at runtime
- **Email**: support@quickbite-api.com

---

**Happy Coding!** 🚀