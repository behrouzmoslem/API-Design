# Skill: api-best-practices-dotnet

## Description
Create a production-ready REST API in C# with versioning, idempotency, rate limiting, monitoring, logging, filtering/sorting/pagination, Swagger, and proper status codes.

## Version
1.0.0

## Author
Your Name

## Tags
csharp, aspnetcore, api, best-practices, rate-limiting, idempotency, monitoring

---

## Steps

### 1. Create Project
```bash
dotnet new web -n ApiDemo && cd ApiDemo
```

### 2. Install Packages
```bash
dotnet add package Swashbuckle.AspNetCore
dotnet add package Microsoft.AspNetCore.OpenApi
```

### 3. Create Models

**Models/Product.cs**
```csharp
namespace ApiDemo.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public int Stock { get; set; }
}
```

**Models/CustomerOrder.cs**
```csharp
namespace ApiDemo.Models;

public class CustomerOrder
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "PENDING";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class OrderItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
```

**Models/QueryParameters.cs**
```csharp
namespace ApiDemo.Models;

public class QueryParameters
{
    public string? Filter { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
```

### 4. Create Repositories

**Repositories/IProductRepository.cs**
```csharp
using ApiDemo.Models;

namespace ApiDemo.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync(QueryParameters query);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> AddAsync(Product product);
    Task<Product> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
}
```

**Repositories/ProductRepository.cs**
```csharp
using System.Collections.Concurrent;
using ApiDemo.Models;

namespace ApiDemo.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ConcurrentDictionary<int, Product> _products = new();
    private int _nextId = 1;

    public ProductRepository()
    {
        // Seed data
    }

    public Task<IEnumerable<Product>> GetAllAsync(QueryParameters query)
    {
        var result = _products.Values.AsEnumerable();

        if (!string.IsNullOrEmpty(query.Filter))
        {
            var parts = query.Filter.Split(':');
            if (parts.Length == 2)
            {
                result = parts[0].ToLower() switch
                {
                    "category" => result.Where(p =>
                        p.Category.Equals(parts[1], StringComparison.OrdinalIgnoreCase)),
                    _ => result
                };
            }
        }

        result = query.Sort?.ToLower() switch
        {
            "price_asc" => result.OrderBy(p => p.Price),
            "price_desc" => result.OrderByDescending(p => p.Price),
            "name" => result.OrderBy(p => p.Name),
            _ => result
        };

        result = result
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize);

        return Task.FromResult(result);
    }

    public Task<Product?> GetByIdAsync(int id)
        => Task.FromResult(_products.GetValueOrDefault(id));

    public Task<Product> AddAsync(Product product)
    {
        product.Id = Interlocked.Increment(ref _nextId);
        _products.TryAdd(product.Id, product);
        return Task.FromResult(product);
    }

    public Task<Product> UpdateAsync(Product product)
    {
        _products[product.Id] = product;
        return Task.FromResult(product);
    }

    public Task<bool> DeleteAsync(int id)
        => Task.FromResult(_products.TryRemove(id, out _));
}
```

### 5. Create Middlewares

**Middleware/IdempotencyMiddleware.cs**
```csharp
using System.Collections.Concurrent;

namespace ApiDemo.Middleware;

public class IdempotencyMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly ConcurrentDictionary<string, CachedResponse> _cache = new();

    public IdempotencyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue("Idempotency-Key", out var idempotencyKey)
            || string.IsNullOrEmpty(idempotencyKey))
        {
            await _next(context);
            return;
        }

        var key = idempotencyKey.ToString();

        if (_cache.TryGetValue(key, out var cached))
        {
            context.Response.StatusCode = cached.StatusCode;
            context.Response.ContentType = cached.ContentType;
            await context.Response.WriteAsync(cached.Body);
            return;
        }

        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        responseBody.Seek(0, SeekOrigin.Begin);
        var bodyText = await new StreamReader(responseBody).ReadToEndAsync();

        _cache[key] = new CachedResponse
        {
            StatusCode = context.Response.StatusCode,
            ContentType = context.Response.ContentType ?? "application/json",
            Body = bodyText
        };

        responseBody.Seek(0, SeekOrigin.Begin);
        await responseBody.CopyToAsync(originalBodyStream);
    }

    private class CachedResponse
    {
        public int StatusCode { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }
}
```

**Middleware/MonitoringMiddleware.cs**
```csharp
using System.Collections.Concurrent;
using System.Diagnostics;

namespace ApiDemo.Middleware;

public class MonitoringMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<MonitoringMiddleware> _logger;
    private static int _totalRequests;
    private static readonly ConcurrentDictionary<int, int> _statusCodeCounts = new();

    public MonitoringMiddleware(RequestDelegate next, ILogger<MonitoringMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString("N");

        context.Response.Headers["X-Request-Id"] = requestId;

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            Interlocked.Increment(ref _totalRequests);
            _statusCodeCounts.AddOrUpdate(
                context.Response.StatusCode,
                1,
                (_, count) => count + 1);

            _logger.LogInformation(
                "RequestId={RequestId} Method={Method} Path={Path} Status={Status} Duration={Duration}ms",
                requestId,
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }

    public static object GetMetrics() => new
    {
        total_requests = _totalRequests,
        status_codes = _statusCodeCounts.ToDictionary(
            kvp => kvp.Key.ToString(),
            kvp => kvp.Value),
        uptime_seconds = (DateTime.UtcNow - Process.GetCurrentProcess().StartTime.ToUniversalTime()).TotalSeconds
    };
}
```

### 6. Create Controllers

**Controllers/ProductsController.cs**
```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ApiDemo.Models;
using ApiDemo.Repositories;

namespace ApiDemo.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[EnableRateLimiting("FixedWindow")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;

    public ProductsController(IProductRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] QueryParameters query)
    {
        var products = await _repository.GetAllAsync(query);
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product is null)
            return NotFound(new { message = $"Product with id {id} not found." });
        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            return BadRequest(new { message = "Name is required." });
        if (product.Price <= 0)
            return BadRequest(new { message = "Price must be greater than zero." });

        var created = await _repository.AddAsync(product);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Product product)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
            return NotFound(new { message = $"Product with id {id} not found." });

        product.Id = id;
        await _repository.UpdateAsync(product);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Product with id {id} not found." });
        return NoContent();
    }
}
```

**Controllers/CustomerOrdersController.cs**
```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ApiDemo.Models;

namespace ApiDemo.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[EnableRateLimiting("FixedWindow")]
public class CustomerOrdersController : ControllerBase
{
    private static readonly List<CustomerOrder> _orders = new();
    private static int _nextId = 1;

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_orders);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
            return NotFound(new { message = $"Order with id {id} not found." });
        return Ok(order);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CustomerOrder order)
    {
        order.Id = _nextId++;
        order.CreatedAt = DateTime.UtcNow;
        _orders.Add(order);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPut("{id:int}/status")]
    public IActionResult UpdateStatus(int id, [FromBody] string status)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
            return NotFound(new { message = $"Order with id {id} not found." });

        order.Status = status;
        return NoContent();
    }
}
```

### 7. Configure Program.cs

```csharp
using ApiDemo.Middleware;
using ApiDemo.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// JSON Logging
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff ";
});

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new() { Title = "API Best Practices Demo", Version = "v1" }));

// Repository
builder.Services.AddSingleton<IProductRepository, ProductRepository>();

// Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("FixedWindow", opt =>
    {
        opt.PermitLimit = 10;
        opt.Window = TimeSpan.FromSeconds(10);
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0;
    });
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = 429;
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            status = 429,
            error = "Too Many Requests",
            message = "Sath 10 darkhast dar 10 saniye por shode ast.",
            retry_after = 10
        });
    };
});

var app = builder.Build();

// Middlewares
app.UseMiddleware<MonitoringMiddleware>();
app.UseMiddleware<IdempotencyMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.MapControllers();

// Metrics endpoint
app.MapGet("/metrics", () => MonitoringMiddleware.GetMetrics())
   .WithName("Metrics")
   .WithOpenApi();

app.MapGet("/", () => "API is running! Use /swagger to test.");

app.Run();
```

---

## Testing Guide

1. Run `dotnet run`
2. Open `https://localhost:5001/swagger` to test endpoints.
3. **Test Idempotency**: Send POST with `Idempotency-Key: abc-123` header — repeat the same request and see cached response.
4. **Test Rate Limiting**: Call GET /api/v1/products 11 times quickly — get 429 on the 11th.
5. **Test Filter/Sort/Pagination**: `GET /api/v1/products?filter=category:electronics&sort=price_asc&page=1&pageSize=2`
6. **Check monitoring**: `GET /metrics` — see total requests and status codes.
7. Observe structured JSON logs in the console with RequestId and duration.
