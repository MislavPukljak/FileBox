# FileBox API

A professional file and folder management API built with Clean Architecture, .NET 9, and PostgreSQL.

## Tech Stack

- **.NET** - Web API
- **PostgreSQL** - Database
- **Entity Framework Core** - ORM
- **FluentValidation** - Request validation
- **Serilog** - Structured logging
- **JWT Authentication** - Secure endpoints
- **Swagger** - API documentation

## Quick Start

### Prerequisites

- .NET 9 SDK
- Docker & Docker Compose

### 1. Start PostgreSQL

```bash
docker compose up -d
```

**Database Credentials:**

- Host: `localhost:5432`
- Database: `FileBoxDb`
- Username: `fileboxuser`
- Password: `FileBox123!`

### 2. Apply Migrations

```bash
cd src/FileBox.Api
dotnet ef database update --project ../FileBox.Infrastructure
```

### 3. Run the Application

```bash
dotnet run
```

The API will be available at `https://localhost:5000` (or check console output for the exact port).

## API Documentation

Open Swagger UI at: `https://localhost:5000`

### Authentication

1. Use the `/api/v1/auth/login` endpoint to get a JWT token:
   - Username: `admin`
   - Password: `Admin123!`

2. Click "Authorize" in Swagger and enter token from response: `<your-token>`

### Important: API Version

When testing endpoints in Swagger, set the version parameter to **`1`** (not `v1`).

## Health Check

Check API health: `GET /health`

## Project Structure

```
FileBox/
├── src/
│   ├── FileBox.Domain/         # Domain entities and exceptions
│   ├── FileBox.Application/    # Business logic, DTOs, services
│   ├── FileBox.Infrastructure/ # EF Core, repositories, database
│   └── FileBox.Api/            # Controllers, middleware, API layer
└── tests/
    └── FileBox.UnitTests/      # Unit tests
```

## Features

- Hierarchical folder management (folders/subfolders)
- File management with name and extension
- Search by exact name (global or within folder)
- Autocomplete (top 10 results starting with query)
- Filter files by extension
- Cascade delete for folders
- Pagination for large datasets
- Global error handling with correlation IDs
- Structured logging

## Running Tests

```bash
dotnet test
```

## Logs

Application logs are stored in `src/FileBox.Api/logs/` directory.
