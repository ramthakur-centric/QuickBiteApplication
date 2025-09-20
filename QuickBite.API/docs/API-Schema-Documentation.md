# QuickBite API Schema Documentation

## Overview
The QuickBite Food Menu Management API provides comprehensive CRUD operations for restaurant menu items with advanced features including pagination, filtering, and data analytics.

## Base URL
- **Development**: `http://localhost:5000`
- **Production**: `https://api.quickbite.com`

## Authentication
Currently, the API operates without authentication. Future versions will include JWT-based authentication.

## Data Models

### MenuItem Entity
The core entity representing a food item in the restaurant menu.

```json
{
  "id": 1,
  "name": "Classic Burger",
  "description": "Juicy beef patty with lettuce, tomato, cheese, and special sauce",
  "price": 12.99,
  "category": "Main Course",
  "dietaryTag": "Vegetarian",
  "isAvailable": true,
  "orderCount": 45,
  "averageRating": 4.2,
  "createdAt": "2025-09-20T06:30:39.238Z",
  "updatedAt": "2025-09-20T06:30:39.238Z"
}
```

### Field Specifications

| Field | Type | Required | Constraints | Description |
|-------|------|----------|-------------|-------------|
| `id` | integer | ✓ (auto) | Primary Key | Unique identifier |
| `name` | string | ✓ | 1-100 chars, unique | Display name |
| `description` | string | ✗ | 0-500 chars | Detailed description |
| `price` | decimal | ✓ | $0.01-$999.99 | Item cost in USD |
| `category` | string | ✓ | 1-50 chars | Food category |
| `dietaryTag` | string | ✗ | 0-100 chars | Dietary restrictions |
| `isAvailable` | boolean | ✓ | true/false | Availability status |
| `orderCount` | integer | ✓ | ≥ 0 | Order frequency |
| `averageRating` | decimal | ✗ | 0.0-5.0 | Customer rating |
| `createdAt` | datetime | ✓ (auto) | ISO 8601 UTC | Creation timestamp |
| `updatedAt` | datetime | ✓ (auto) | ISO 8601 UTC | Last update timestamp |

## API Endpoints

### 1. Get All Menu Items
```http
GET /api/menuitems
```

**Query Parameters:**
- `page` (integer, optional): Page number (default: 1)
- `pageSize` (integer, optional): Items per page (default: 10, max: 100)
- `category` (string, optional): Filter by category
- `dietaryTag` (string, optional): Filter by dietary tag
- `isAvailable` (boolean, optional): Filter by availability
- `minPrice` (decimal, optional): Minimum price filter
- `maxPrice` (decimal, optional): Maximum price filter
- `sortBy` (string, optional): Sort field (name, price, rating, orderCount)
- `sortOrder` (string, optional): Sort direction (asc, desc)

**Response (200 OK):**
```json
{
  "items": [
    {
      "id": 1,
      "name": "Classic Burger",
      "description": "Juicy beef patty with lettuce, tomato, cheese, and special sauce",
      "price": 12.99,
      "category": "Main Course",
      "dietaryTag": null,
      "createdAt": "2025-09-20T06:30:39.238Z",
      "updatedAt": "2025-09-20T06:30:39.238Z"
    }
  ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalItems": 25,
  "totalPages": 3,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

### 2. Get Menu Item by ID
```http
GET /api/menuitems/{id}
```

**Path Parameters:**
- `id` (integer, required): Menu item ID

**Response (200 OK):**
```json
{
  "id": 1,
  "name": "Classic Burger",
  "description": "Juicy beef patty with lettuce, tomato, cheese, and special sauce",
  "price": 12.99,
  "category": "Main Course",
  "dietaryTag": null,
  "createdAt": "2025-09-20T06:30:39.238Z",
  "updatedAt": "2025-09-20T06:30:39.238Z"
}
```

**Response (404 Not Found):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "detail": "Menu item with ID 999 was not found."
}
```

### 3. Create New Menu Item
```http
POST /api/menuitems
```

**Request Body:**
```json
{
  "name": "Classic Burger",
  "description": "Juicy beef patty with lettuce, tomato, cheese, and special sauce",
  "price": 12.99,
  "category": "Main Course",
  "dietaryTag": "Vegetarian"
}
```

**Response (201 Created):**
```json
{
  "id": 1,
  "name": "Classic Burger",
  "description": "Juicy beef patty with lettuce, tomato, cheese, and special sauce",
  "price": 12.99,
  "category": "Main Course",
  "dietaryTag": "Vegetarian",
  "createdAt": "2025-09-20T06:30:39.238Z",
  "updatedAt": "2025-09-20T06:30:39.238Z"
}
```

**Response (400 Bad Request):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": ["Name is required"],
    "Price": ["Price must be between $0.01 and $999.99"]
  }
}
```

### 4. Update Menu Item
```http
PUT /api/menuitems/{id}
```

**Path Parameters:**
- `id` (integer, required): Menu item ID

**Request Body:**
```json
{
  "name": "Premium Classic Burger",
  "description": "Premium beef patty with lettuce, tomato, cheese, and special sauce",
  "price": 15.99,
  "category": "Main Course",
  "dietaryTag": null
}
```

**Response (200 OK):**
```json
{
  "id": 1,
  "name": "Premium Classic Burger",
  "description": "Premium beef patty with lettuce, tomato, cheese, and special sauce",
  "price": 15.99,
  "category": "Main Course",
  "dietaryTag": null,
  "createdAt": "2025-09-20T06:30:39.238Z",
  "updatedAt": "2025-09-20T07:15:42.123Z"
}
```

### 5. Delete Menu Item
```http
DELETE /api/menuitems/{id}
```

**Path Parameters:**
- `id` (integer, required): Menu item ID

**Response (204 No Content):**
```
(Empty response body)
```

**Response (404 Not Found):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "detail": "Menu item with ID 999 was not found."
}
```

## Status Codes

| Code | Description |
|------|-------------|
| 200 | OK - Request successful |
| 201 | Created - Resource created successfully |
| 204 | No Content - Resource deleted successfully |
| 400 | Bad Request - Invalid request data |
| 404 | Not Found - Resource not found |
| 409 | Conflict - Resource already exists |
| 500 | Internal Server Error - Server error |

## Categories

Supported food categories:
- Appetizer
- Main Course
- Salad
- Soup
- Dessert
- Beverage
- Side Dish
- Pizza
- Pasta
- Seafood

## Dietary Tags

Supported dietary tags:
- Vegetarian
- Vegan
- Gluten-Free
- Dairy-Free
- Nut-Free
- Low-Carb
- Keto
- Paleo
- Halal
- Kosher
- Spicy

## Database Schema

### SQLite Table Structure

```sql
CREATE TABLE MenuItems (
    Id INTEGER NOT NULL CONSTRAINT PK_MenuItems PRIMARY KEY AUTOINCREMENT,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    Price DECIMAL(10,2) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    DietaryTag NVARCHAR(100) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsAvailable BOOLEAN NOT NULL DEFAULT 1,
    OrderCount INTEGER NOT NULL DEFAULT 0,
    AverageRating DECIMAL(2,1) NULL
);

-- Indexes for performance optimization
CREATE INDEX IX_MenuItems_Category ON MenuItems (Category);
CREATE INDEX IX_MenuItems_DietaryTag ON MenuItems (DietaryTag);
CREATE INDEX IX_MenuItems_IsAvailable ON MenuItems (IsAvailable);
CREATE INDEX IX_MenuItems_Price ON MenuItems (Price);
CREATE INDEX IX_MenuItems_Category_IsAvailable ON MenuItems (Category, IsAvailable);
CREATE UNIQUE INDEX IX_MenuItems_Name_Unique ON MenuItems (Name);
```

## Error Handling

All errors follow RFC 7807 Problem Details format:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "The request contains invalid data.",
  "instance": "/api/menuitems",
  "errors": {
    "Name": ["Name is required"],
    "Price": ["Price must be between $0.01 and $999.99"]
  }
}
```

## Rate Limiting

Currently no rate limiting is implemented. Future versions will include:
- 100 requests per minute per IP
- 1000 requests per hour per IP

## Versioning

API versioning will be implemented using URL versioning:
- Current: `/api/menuitems`
- Future: `/api/v2/menuitems`