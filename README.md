# MiniInventory.API

A .NET 8 Web API for inventory and category management built with Database-First EF Core, Repository Pattern, DTOs, Scoped DI, and JWT Bearer authentication.

## Highlights
- **Authentication & Authorization:** `/api/Auth/register` and `/api/Auth/login` with password hashing, JWT tokens, and role-based access control (RBAC).
- **Endpoints:** Categories CRUD (`GET`, `POST`, `PUT`, `DELETE`, `GET /api/Categories/{id}/products`) and protected Inventory routes.
- **Validation & Status Codes:** Verified `400` validation errors, `401` unauthorized access, `409` duplicate username conflicts, `200` authorized reads, and `204` deletions via Swagger UI.

## Local Setup
1. Configure `ConnectionStrings:DefaultConnection` and `Jwt:Key` via User Secrets or environment variables (do not commit real secrets).
2. Run the API and open `https://localhost:7070/swagger/index.html`.
3. Register or log in, copy the raw `token`, and authorize in Swagger UI.
