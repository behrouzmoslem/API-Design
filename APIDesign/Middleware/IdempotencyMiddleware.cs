using System.Collections.Concurrent;

namespace ApiDemo.Middleware
{
    public class IdempotencyMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly ConcurrentDictionary<string, CachedResponse> _cache = new();
        private const int CacheDurationMinutes = 30;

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
            var responseBodyText = await new StreamReader(responseBody).ReadToEndAsync();

            var newResponse = new CachedResponse
            {
                StatusCode = context.Response.StatusCode,
                ContentType = context.Response.ContentType ?? "application/json",
                Body = responseBodyText
            };

            _cache[key] = newResponse;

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
}
