# Shared.Common

This library contains common DTOs and utilities shared across all microservices in the Nike Franchise Management system.

## Purpose

Following microservices best practices, this library provides **shared contracts and common types** that are used across multiple services, ensuring consistency and reducing code duplication.

## What's Included

### 📦 DTOs (Data Transfer Objects)

#### `PagedResult<T>`
Generic pagination container for API responses.

**Properties:**
- `IEnumerable<T> Items` - The items for the current page
- `int TotalCount` - Total number of items across all pages
- `int Page` - Current page number (1-based)
- `int PageSize` - Number of items per page
- `int TotalPages` - Total number of pages (computed)
- `bool HasPrevious` - Indicates if there is a previous page
- `bool HasNext` - Indicates if there is a next page

**Usage Example:**
```csharp
public async Task<PagedResult<ProductResponse>> SearchProductsAsync(ProductSearchRequest request)
{
    // ... apply filters and pagination ...
    
    return new PagedResult<ProductResponse>
    {
        Items = products,
        TotalCount = totalCount,
        Page = request.Page,
        PageSize = request.PageSize
    };
}
```

## Services Using This Library

✅ **Product Service** - Product, Category, ProductVariant pagination  
✅ **Inventory Service** - Stock inventory search with pagination  
✅ **UserProfile Service** - User profile search with pagination  

## Architecture Notes

### ✅ This is Still Microservices!

Sharing common DTOs like `PagedResult<T>` does **NOT** violate microservices principles because:

1. ✅ **No business logic** - Only data structures
2. ✅ **No database coupling** - Each service has its own database
3. ✅ **Services remain independent** - Can deploy separately
4. ✅ **Loose coupling** - Only sharing API response format
5. ✅ **Industry best practice** - Used by Netflix, Uber, Microsoft, etc.

### ❌ What Would Break Microservices

- ❌ Sharing domain entities
- ❌ Shared database access
- ❌ Shared business logic
- ❌ Tight coupling between services

## Adding This Library to New Services

1. Add project reference:
```bash
dotnet add YourService.Application/YourService.Application.csproj reference ../../../Shared/Shared.Common/Shared.Common.csproj
```

2. Add using statement:
```csharp
using Shared.Common.Dtos;
```

3. Use in your code:
```csharp
public async Task<PagedResult<YourDto>> SearchAsync(SearchRequest request)
{
    // Your implementation
}
```

## Benefits

✅ **Single Source of Truth** - One definition, consistent everywhere  
✅ **Easy Maintenance** - Update once, applies to all services  
✅ **Type Safety** - Compiler ensures consistency  
✅ **DRY Principle** - Don't Repeat Yourself  
✅ **Professional** - Industry-standard approach  

## Version

- Target Framework: **.NET 10**
- C# Version: **14.0**
