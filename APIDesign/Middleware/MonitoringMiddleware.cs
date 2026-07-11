using System.Diagnostics;
using System.Text.Json;

namespace ApiDemo.Middleware
{
    public class MonitoringMiddleware
    {
        private readonly RequestDelegate _next;
        private static int _totalRequests;
        private static int _successfulRequests;
        private static int _failedRequests;
        private static readonly Dictionary<string, int> _endpointCounts = new();
        private static readonly List<double> _responseTimes = new();
        private static readonly object _lock = new();

        public MonitoringMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var endpoint = $"{context.Request.Method} {context.Request.Path}";

            try
            {
                await _next(context);
                stopwatch.Stop();

                lock (_lock)
                {
                    _totalRequests++;
                    if (context.Response.StatusCode < 400)
                        _successfulRequests++;
                    else
                        _failedRequests++;

                    if (!_endpointCounts.ContainsKey(endpoint))
                        _endpointCounts[endpoint] = 0;
                    _endpointCounts[endpoint]++;

                    _responseTimes.Add(stopwatch.Elapsed.TotalMilliseconds);
                }

                context.Response.Headers["X-Response-Time"] = $"{stopwatch.Elapsed.TotalMilliseconds:F2}ms";
            }
            catch (Exception)
            {
                stopwatch.Stop();
                lock (_lock)
                {
                    _totalRequests++;
                    _failedRequests++;
                    _responseTimes.Add(stopwatch.Elapsed.TotalMilliseconds);
                }
                throw;
            }
        }

        public static object GetMetrics()
        {
            lock (_lock)
            {
                return new
                {
                    totalRequests = _totalRequests,
                    successfulRequests = _successfulRequests,
                    failedRequests = _failedRequests,
                    averageResponseTimeMs = _responseTimes.Count > 0
                        ? Math.Round(_responseTimes.Average(), 2)
                        : 0,
                    endpoints = _endpointCounts,
                    timestamp = DateTime.UtcNow
                };
            }
        }
    }
}
