# ECommerce Session 03

This is a separate continuation of the ECommerce catalog API. It adds the features from the Session 03 recordings: a shared API base controller, the Specification pattern, related brand/type loading, filtering, name search, ordering, pagination, and a paginated result.

## Projects

- `ECommerce.API` — REST endpoints, shared API controller, and sample requests.
- `ECommerce.Application` — product specifications, query parameters, DTOs, result handling, and services.
- `ECommerce.Domain` — entities, repository contracts, and reusable specification rules.
- `ECommerce.InfraStructure` — EF Core specification evaluator, repositories, Unit of Work, and seed data.

## Open and run

1. Open `ECommerceSession03.sln` in Visual Studio 2022.
2. Set `ECommerce.API` as the startup project.
3. Choose the `https` launch profile and press the green Start button.
4. Open `/swagger` to try the endpoints.

The API uses the same LocalDB connection and sample catalog as the previous session. Update `ECommerce.API/appsettings.json` if your SQL Server instance uses a different connection string.

## Product endpoints

- `GET /api/products` — returns products with their brand and type, along with `PageIndex`, `PageSize`, `Count`, `TotalPages`, and `Data`.
- `GET /api/products/{id}` — returns one product with brand and type.
- `GET /api/products?brandId=1&typeId=2` — optionally filters by brand and/or type.
- `GET /api/products?search=shirt` — searches product names.
- `GET /api/products?sort=priceDesc` — sorts by name or price, ascending or descending (`nameAsc`, `nameDesc`, `priceAsc`, `priceDesc`).
- `GET /api/products?pageIndex=2&pageSize=6` — gets a page of results. Page index starts at 1 and page size is capped at 50.
- `GET /api/products/brands` and `GET /api/products/types` — list lookup values.

`ECommerce.API/ECommerce.API.http` contains sample requests for these cases.
