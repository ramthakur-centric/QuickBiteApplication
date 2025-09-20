# QuickBite Food Menu Management API

A secure, well-tested, and documented RESTful API for restaurant menu management, built with .NET 8 and SQLite.

## 🚀 Features

- **CRUD Operations**: Complete Create, Read, Update, Delete operations for menu items
- **SQLite Database**: Lightweight, embedded database for data persistence
- **Swagger/OpenAPI**: Interactive API documentation
- **Entity Framework Core**: Modern ORM for database operations
- **Docker Support**: Containerized deployment ready
- **Test-Driven Development**: Built following TDD principles

## 📋 Requirements

- .NET 8.0 SDK
- SQLite
- Docker (optional, for containerized deployment)

## 🛠 Getting Started

### Local Development

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd QuickBite.API
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Access Swagger UI**
   - Navigate to `https://localhost:7071` or `http://localhost:5000`
   - Swagger UI will be available at the root URL in development mode

### Docker Deployment

1. **Build Docker image**
   ```bash
   docker build -t quickbite-api .
   ```

2. **Run container**
   ```bash
   docker run -p 8080:8080 quickbite-api
   ```

## 📊 Database

The application uses SQLite with Entity Framework Core. The database file will be created automatically when the application starts.

- **Development**: `quickbite-dev.db`
- **Production**: `quickbite.db`

## 🔗 API Endpoints

### Health Check
- `GET /api/health` - Check API health status

### Menu Items (To be implemented)
- `GET /api/menuitems` - Get all menu items
- `GET /api/menuitems/{id}` - Get specific menu item
- `POST /api/menuitems` - Create new menu item
- `PUT /api/menuitems/{id}` - Update menu item
- `DELETE /api/menuitems/{id}` - Delete menu item

## 🏗 Project Structure

```
QuickBite.API/
├── Controllers/          # API Controllers
├── Data/                # Database Context
├── Models/              # Entity Models
├── Properties/          # Launch settings
├── appsettings.json     # Configuration
├── Program.cs           # Application entry point
├── Dockerfile           # Docker configuration
└── QuickBite.API.csproj # Project file
```

## 📦 Dependencies

- **Microsoft.AspNetCore.OpenApi** - OpenAPI support
- **Microsoft.EntityFrameworkCore.Sqlite** - SQLite provider
- **Microsoft.EntityFrameworkCore.Tools** - EF Core tools
- **Swashbuckle.AspNetCore** - Swagger UI

## 🧪 Testing

This project follows Test-Driven Development (TDD) principles. Tests will be implemented as features are developed.

## 📝 Documentation

API documentation is automatically generated using Swagger/OpenAPI and is available at the root URL when running in development mode.

## 🔒 Security

- Parameterized queries through Entity Framework Core
- Input validation on all models
- No raw SQL concatenation
- Secure error handling

## 🚀 Deployment

The application includes a Dockerfile for containerized deployment. The container exposes port 8080 and is ready for production deployment.

## 📄 License

This project is licensed under the MIT License.