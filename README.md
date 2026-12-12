# NZWalks API

An ASP.NET Core Web API for managing New Zealand walking regions. It uses Entity Framework Core with SQL Server.

## Repository pattern for Regions

Previously, `RegionsController` queried the database and saved changes directly through `NZWalksDbContext`.

**Before**

```text
RegionsController → NZWalksDbContext → Database
```

**After**

```text
RegionsController → IRegionRepository → SQLRegionRepository → NZWalksDbContext → Database
```



- [RegionsController](NZWalks.API/Controllers/RegionsController.cs) receives `IRegionRepository` through constructor injection. It handles HTTP requests, maps request DTOs to domain models and selects the response status.
- [IRegionRepository](NZWalks.API/Repositories/IRegionRepository.cs) defines five asynchronous operations on `Region` entities.
- [SQLRegionRepository](NZWalks.API/Repositories/SQLRegionRepository.cs) runs EF Core queries through `NZWalksDbContext` and persists writes with `SaveChangesAsync()`.

[Program.cs](NZWalks.API/Program.cs) registers the repository with a scoped lifetime. Services that request `IRegionRepository` within the same HTTP request share one instance.

```csharp
builder.Services.AddScoped<IRegionRepository, SQLRegionRepository>();
```

## Regions endpoints

| Request | Repository method | Success |
| --- | --- | --- |
| `GET /api/regions` | `GetAllAsync()` | 200 with regions sorted by name |
| `GET /api/regions/{id}` | `GetByIdAsync(id)` | 200 with the region |
| `POST /api/regions` | `CreateAsync(region)` | 201 with the new region and its location |
| `PUT /api/regions/{id}` | `UpdateAsync(id, region)` | 200 with the updated region |
| `DELETE /api/regions/{id}` | `DeleteAsync(id)` | 204 with no response body |

The `id` is a GUID. When a lookup, update or delete finds no matching region, the repository returns `null` and the controller responds with `404 Not Found`.

## DTO mapping and expression trees

The controller maps `AddRegionRequestDto` and `UpdateRegionRequestDto` to `Region` before calling the repository. For responses, it compiles `ToDtoExpression` once into a delegate named `ToDto`.

For example, `GetAllAsync()` loads regions in name order using `AsNoTracking()`. The controller then calls `regions.Select(ToDto).ToList()` in memory to produce the response. The expression tree previously ran as part of the EF Core query.
