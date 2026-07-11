# API Design Best Practices Demo

A production-ready ASP.NET Core Web API demonstrating best practices including rate limiting, idempotency, monitoring, structured logging, and Swagger documentation.

## Tech Stack

- **Framework:** ASP.NET Core 9.0
- **Swagger:** Swashbuckle.AspNetCore 7.2.0
- **OpenApi:** Microsoft.AspNetCore.OpenApi 9.0.0

## Project Structure

```
APIDesign/
├── APIDesign.csproj
├── Program.cs                          # App entry point + DI configuration
├── Controllers/
│   └── ProductsController.cs           # RESTful CRUD endpoints
├── Middleware/
│   ├── MonitoringMiddleware.cs         # Request tracking + /metrics endpoint
│   └── IdempotencyMiddleware.cs        # Duplicate request prevention
└── Repositories/
    ├── IProductRepository.cs           # Repository interface + Product model
    └── ProductRepository.cs            # In-memory data store
```

## Features

### 1. Rate Limiting
Fixed window limiter: **10 requests per 10 seconds**. Returns `429 Too Many Requests` with retry info when exceeded.

```
[EnableRateLimiting("FixedWindow")] on ProductsController
```

### 2. Idempotency
Send `Idempotency-Key: your-key` header with POST/PUT requests. Repeating the same key returns cached response instead of re-executing.

```
POST /api/products  +  Header: Idempotency-Key: order-123
POST /api/products  +  Header: Idempotency-Key: order-123  (cached response)
```

### 3. Monitoring
`GET /metrics` returns total requests, success/fail counts, average response time, and per-endpoint hit counts. Each response includes `X-Response-Time` header.

### 4. Structured JSON Logging
Console output is JSON-formatted with scopes, timestamps, and request metadata.

### 5. Swagger UI
Available at `/swagger` in Development mode.

## API Endpoints

| Method | Endpoint | Description | Status Codes |
|--------|----------|-------------|--------------|
| `GET` | `/api/products` | List all products | 200 |
| `GET` | `/api/products/{id}` | Get product by ID | 200, 404 |
| `POST` | `/api/products` | Create product | 201, 400 |
| `PUT` | `/api/products/{id}` | Update product | 204, 400, 404 |
| `DELETE` | `/api/products/{id}` | Delete product | 204, 404 |
| `GET` | `/metrics` | Monitoring metrics | 200 |
| `GET` | `/` | Health check | 200 |

## Running

```bash
cd APIDesign
dotnet run
```

Open `https://localhost:5001/swagger` to test.

## Testing Examples

```bash
# Get all products
curl https://localhost:5001/api/products

# Create product
curl -X POST https://localhost:5001/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Keyboard","price":500000,"description":"Mechanical keyboard"}'

# Idempotent request
curl -X POST https://localhost:5001/api/products \
  -H "Idempotency-Key: my-unique-key" \
  -H "Content-Type: application/json" \
  -d '{"name":"Mouse","price":200000,"description":"Wireless mouse"}'

# Check metrics
curl https://localhost:5001/metrics
```
