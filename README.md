# IT Asset Tracker (C# / ASP.NET Core + SQLite)
Small demo app to track IT assets (laptops, monitors, routers).
Backend: ASP.NET Core Minimal API (C#) + EF Core + SQLite
Frontend: static HTML + vanilla JS (fetch)

## Requirements
- .NET SDK (7.0 or 8.0 recommended)
- (optional) dotnet-ef tool if you want to run migrations

## Quick start
1. dotnet restore
2. dotnet ef migrations add Initial
3. dotnet ef database update
4. dotnet run
5. Open http://localhost:5000

## Endpoints
- GET /api/assets
- POST /api/assets
- PUT /api/assets/{id}
- DELETE /api/assets/{id}
