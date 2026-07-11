using ApiDemo.Middleware;
using Microsoft.AspNetCore.Http;
using System.Text;
using Xunit;

namespace APIDesign.Tests.Middleware;

public class IdempotencyMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_NoIdempotencyKey_CallsNextNormally()
    {
        var called = false;
        var middleware = new IdempotencyMiddleware(ctx =>
        {
            called = true;
            return Task.CompletedTask;
        });
        var context = new DefaultHttpContext();

        await middleware.InvokeAsync(context);

        Assert.True(called);
    }

    [Fact]
    public async Task InvokeAsync_WithIdempotencyKey_CallsNext()
    {
        var called = false;
        var middleware = new IdempotencyMiddleware(ctx =>
        {
            called = true;
            ctx.Response.StatusCode = 200;
            return Task.CompletedTask;
        });
        var context = new DefaultHttpContext();
        context.Request.Headers["Idempotency-Key"] = "test-key-1";

        await middleware.InvokeAsync(context);

        Assert.True(called);
    }

    [Fact]
    public async Task InvokeAsync_DuplicateKey_ReturnsCachedResponse()
    {
        var callCount = 0;
        var middleware = new IdempotencyMiddleware(ctx =>
        {
            callCount++;
            ctx.Response.StatusCode = 200;
            ctx.Response.ContentType = "application/json";
            return ctx.Response.WriteAsync($"{{\"call\":{callCount}}}");
        });

        var key = $"unique-key-{Guid.NewGuid()}";

        var context1 = new DefaultHttpContext();
        context1.Request.Headers["Idempotency-Key"] = key;
        var stream1 = new MemoryStream();
        context1.Response.Body = stream1;

        await middleware.InvokeAsync(context1);

        var context2 = new DefaultHttpContext();
        context2.Request.Headers["Idempotency-Key"] = key;
        var stream2 = new MemoryStream();
        context2.Response.Body = stream2;

        await middleware.InvokeAsync(context2);

        Assert.Equal(1, callCount);
        Assert.Equal(200, context2.Response.StatusCode);

        stream2.Seek(0, SeekOrigin.Begin);
        var body = await new StreamReader(stream2).ReadToEndAsync();
        Assert.Contains("\"call\":1", body);
    }

    [Fact]
    public async Task InvokeAsync_DifferentKeys_CallsNextSeparately()
    {
        var callCount = 0;
        var middleware = new IdempotencyMiddleware(ctx =>
        {
            callCount++;
            ctx.Response.StatusCode = 200;
            ctx.Response.ContentType = "application/json";
            return ctx.Response.WriteAsync($"{{\"call\":{callCount}}}");
        });

        var context1 = new DefaultHttpContext();
        context1.Request.Headers["Idempotency-Key"] = "key-a";
        context1.Response.Body = new MemoryStream();
        await middleware.InvokeAsync(context1);

        var context2 = new DefaultHttpContext();
        context2.Request.Headers["Idempotency-Key"] = "key-b";
        context2.Response.Body = new MemoryStream();
        await middleware.InvokeAsync(context2);

        Assert.Equal(2, callCount);
    }
}
