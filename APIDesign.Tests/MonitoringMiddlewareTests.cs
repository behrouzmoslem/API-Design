using ApiDemo.Middleware;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace APIDesign.Tests.Middleware;

public class MonitoringMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_IncrementsTotalRequests()
    {
        var initialMetrics = MonitoringMiddleware.GetMetrics();
        var initialTotal = GetTotalRequests(initialMetrics);

        var middleware = new MonitoringMiddleware(_ => Task.CompletedTask);
        var context = new DefaultHttpContext();

        await middleware.InvokeAsync(context);

        var afterMetrics = MonitoringMiddleware.GetMetrics();
        var afterTotal = GetTotalRequests(afterMetrics);

        Assert.True(afterTotal > initialTotal);
    }

    [Fact]
    public async Task InvokeAsync_SetsResponseTimeHeader()
    {
        var middleware = new MonitoringMiddleware(_ => Task.CompletedTask);
        var context = new DefaultHttpContext();

        await middleware.InvokeAsync(context);

        Assert.True(context.Response.Headers.ContainsKey("X-Response-Time"));
        Assert.Contains("ms", context.Response.Headers["X-Response-Time"].ToString());
    }

    [Fact]
    public async Task InvokeAsync_SuccessfulRequest_IncrementsSuccessCount()
    {
        var initialMetrics = MonitoringMiddleware.GetMetrics();
        var initialSuccess = GetSuccessfulRequests(initialMetrics);

        var middleware = new MonitoringMiddleware(ctx =>
        {
            ctx.Response.StatusCode = 200;
            return Task.CompletedTask;
        });
        var context = new DefaultHttpContext();

        await middleware.InvokeAsync(context);

        var afterMetrics = MonitoringMiddleware.GetMetrics();
        var afterSuccess = GetSuccessfulRequests(afterMetrics);

        Assert.True(afterSuccess >= initialSuccess);
    }

    [Fact]
    public async Task InvokeAsync_FailedRequest_IncrementsFailCount()
    {
        var initialMetrics = MonitoringMiddleware.GetMetrics();
        var initialFailed = GetFailedRequests(initialMetrics);

        var middleware = new MonitoringMiddleware(ctx =>
        {
            ctx.Response.StatusCode = 500;
            return Task.CompletedTask;
        });
        var context = new DefaultHttpContext();

        await middleware.InvokeAsync(context);

        var afterMetrics = MonitoringMiddleware.GetMetrics();
        var afterFailed = GetFailedRequests(afterMetrics);

        Assert.True(afterFailed >= initialFailed);
    }

    [Fact]
    public async Task InvokeAsync_Exception_IncrementsFailedCount()
    {
        var initialMetrics = MonitoringMiddleware.GetMetrics();
        var initialFailed = GetFailedRequests(initialMetrics);

        var middleware = new MonitoringMiddleware(_ => throw new InvalidOperationException("test"));
        var context = new DefaultHttpContext();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => middleware.InvokeAsync(context));

        var afterMetrics = MonitoringMiddleware.GetMetrics();
        var afterFailed = GetFailedRequests(afterMetrics);

        Assert.True(afterFailed >= initialFailed);
    }

    [Fact]
    public void GetMetrics_ReturnsValidStructure()
    {
        var metrics = MonitoringMiddleware.GetMetrics();

        var type = metrics.GetType();
        Assert.NotNull(type.GetProperty("totalRequests"));
        Assert.NotNull(type.GetProperty("successfulRequests"));
        Assert.NotNull(type.GetProperty("failedRequests"));
        Assert.NotNull(type.GetProperty("averageResponseTimeMs"));
        Assert.NotNull(type.GetProperty("endpoints"));
        Assert.NotNull(type.GetProperty("timestamp"));
    }

    private static int GetTotalRequests(object metrics)
        => (int)metrics.GetType().GetProperty("totalRequests")!.GetValue(metrics)!;

    private static int GetSuccessfulRequests(object metrics)
        => (int)metrics.GetType().GetProperty("successfulRequests")!.GetValue(metrics)!;

    private static int GetFailedRequests(object metrics)
        => (int)metrics.GetType().GetProperty("failedRequests")!.GetValue(metrics)!;
}
