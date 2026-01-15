# InventoryApi (.NET 8) — REST API + EF Core + SQLite

API REST para gestionar un inventario de productos, con persistencia en SQLite mediante Entity Framework Core y pruebas desde Swagger (OpenAPI).

## Stack
- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core 8
- SQLite
- Swagger / OpenAPI

## Features
- CRUD de productos (GET/POST/PUT/PATCH/DELETE)
- SKU único (conflicto 409 si está duplicado)
- Regla de negocio: el stock no puede quedar negativo
- Ajuste de stock por delta (`PATCH /api/products/{id}/stock?delta=-3`)
- Reportes:
  - Stock bajo
  - Total stock por categoría
  - Valor total del inventario

## Cómo correr el proyecto
1. Clonar el repo
2. Restaurar dependencias (si hace falta)
3. Ejecutar:

```bash
dotnet run
