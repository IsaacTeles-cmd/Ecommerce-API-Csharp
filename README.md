# EcommerceApi

A RESTful API for e-commerce operations built with ASP.NET Core, following Clean Architecture principles. Covers authentication, product management, and order processing with real-world patterns such as JWT with refresh tokens, soft delete, price locking, and stock control.

## Architecture

The project is structured in four layers with strict dependency rules — each layer depends only on the layer below it:

```
src/
  EcommerceApi.Domain/          # Entities, interfaces, domain exceptions
  EcommerceApi.Application/     # Use cases, DTOs, CQRS handlers (MediatR)
  EcommerceApi.Infrastructure/  # EF Core, repositories, JWT, BCrypt
  EcommerceApi.Api/             # Controllers, middleware, Program.cs

tests/
  EcommerceApi.UnitTests/       # Handler tests with Moq
  EcommerceApi.IntegrationTests # HTTP pipeline tests with in-memory database
```

## Tech Stack

- .NET 10 / ASP.NET Core
- Entity Framework Core + PostgreSQL (Npgsql)
- MediatR (CQRS pattern)
- JWT Bearer Authentication (access token + refresh token)
- BCrypt password hashing
- xUnit + Moq + FluentAssertions
- Docker + Docker Compose

## Features

**Authentication**
- User registration and login with JWT access and refresh tokens
- Refresh token rotation (one-time use)
- Role-based access control: Customer and Admin

**Products**
- Full CRUD with Admin authorization
- Pagination, search by name, and filter by category
- Soft delete (records are deactivated, not removed)

**Orders**
- Multi-item order creation with automatic stock validation
- Price locking at the time of purchase
- Order cancellation with stock restoration
- Status flow: Pending, Paid, Shipped, Delivered, Cancelled

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download)
- [Docker](https://www.docker.com/)

### Setup

1. Clone the repository:

```bash
git clone https://github.com/your-username/ecommerce-api-csharp.git
cd ecommerce-api-csharp
```

2. Copy the example settings and fill in your values:

```bash
cp src/EcommerceApi.Api/appsettings.example.json src/EcommerceApi.Api/appsettings.json
```

3. Start the database:

```bash
docker compose up -d
```

4. Run database migrations:

```bash
dotnet ef database update --project src/EcommerceApi.Infrastructure --startup-project src/EcommerceApi.Api
```

5. Start the API:

```bash
dotnet run --project src/EcommerceApi.Api
```

The API will be available at `http://localhost:5141`.

## API Endpoints

### Authentication

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/api/auth/register` | Public | Register a new user |
| POST | `/api/auth/login` | Public | Authenticate and receive tokens |
| POST | `/api/auth/refresh-token` | Public | Rotate refresh token |

### Products

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/products` | Public | List products with pagination and filters |
| POST | `/api/products` | Admin | Create a product |
| PUT | `/api/products/{id}` | Admin | Update a product |
| DELETE | `/api/products/{id}` | Admin | Soft delete a product |

Query parameters for listing: `page`, `pageSize`, `search`, `categoryId`.

### Orders

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/orders` | Customer | List authenticated user's orders |
| POST | `/api/orders` | Customer | Create an order |
| POST | `/api/orders/{id}/cancel` | Customer | Cancel a pending order |

## Request Examples

**Register:**
```json
POST /api/auth/register
{
  "name": "John Doe",
  "email": "john@example.com",
  "password": "Password@123"
}
```

**Create order:**
```json
POST /api/orders
Authorization: Bearer {access_token}

{
  "items": [
    { "productId": "uuid-here", "quantity": 2 }
  ]
}
```

## Running Tests

```bash
dotnet test
```

The test suite includes 13 tests across two projects:

- **Unit tests**: handler logic tested in isolation using Moq
- **Integration tests**: full HTTP pipeline tested against an in-memory database

## Environment Variables

| Key | Description |
|-----|-------------|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string |
| `Jwt__Secret` | HMAC-SHA256 signing key (minimum 32 characters) |
| `Jwt__Issuer` | Token issuer |
| `Jwt__Audience` | Token audience |
| `Jwt__ExpiresInMinutes` | Access token lifetime in minutes |

## Project Decisions

**Clean Architecture**: dependency direction is always inward. The Domain layer has no external dependencies. Application depends only on Domain. Infrastructure implements the interfaces defined in the inner layers. The Api layer wires everything together via dependency injection.

**Price locking**: order items store the unit price at the time of purchase. Updating a product price later does not affect existing orders.

**Soft delete**: deleting a product sets `IsActive = false`. A global EF Core query filter ensures inactive products are excluded from all queries automatically.

**Refresh token rotation**: each refresh token is single-use. On every refresh, the old token is invalidated and a new one is issued.

## License

MIT