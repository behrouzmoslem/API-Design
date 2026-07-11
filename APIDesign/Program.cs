using ApiDemo.Middleware;
using ApiDemo.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading.RateLimiting;

namespace APIDesign
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            var builder = WebApplication.CreateBuilder(args);

            // 1. تنظیمات لاگ به فرمت JSON
            builder.Logging.ClearProviders();
            builder.Logging.AddJsonConsole(options =>
            {
                options.IncludeScopes = true;
                options.TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff ";
            });

            // 2. افزودن کنترلرها و Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { Title = "API Best Practices Demo", Version = "v1" });
            });

            // 3. ثبت ریپازیتوری
            builder.Services.AddSingleton<IProductRepository, ProductRepository>();

            // 4. تنظیمات Rate Limiting (محدودیت ۱۰ درخواست در ۱۰ ثانیه)
            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("FixedWindow", opt =>
                {
                    opt.PermitLimit = 10;
                    opt.Window = TimeSpan.FromSeconds(10);
                    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    opt.QueueLimit = 0;
                });
                // در صورت عبور از محدودیت، کد ۴۲۹ برمی‌گردد
                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    await context.HttpContext.Response.WriteAsJsonAsync(new
                    {
                        status = 429,
                        error = "Too Many Requests",
                        message = "سقف ۱۰ درخواست در ۱۰ ثانیه پر شده است. لطفاً کمی صبر کنید.",
                        retry_after = 10
                    });
                };
            });

            var app = builder.Build();

            // 5. میدل‌ورهای سفارشی (ترتیب مهم است!)
            app.UseMiddleware<MonitoringMiddleware>(); // اول لاگ و متریک
            app.UseMiddleware<IdempotencyMiddleware>(); // بعد ایدمپوتنسی

            // 6. میدل‌ورهای داخلی
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseRateLimiter();   // فعال‌سازی Rate Limiting
            app.MapControllers();   // نگاشت کنترلرها

            // 7. Endpoint مخصوص مونیتورینگ (مشابه Prometheus)
            app.MapGet("/metrics", () => MonitoringMiddleware.GetMetrics())
               .WithName("Metrics")
               .WithOpenApi();

            // 8. یک صفحه‌ی خوش‌آمدگویی ساده
            app.MapGet("/", () => "API is running! Use /swagger to test.");

            app.Run();
        }
    }
}
