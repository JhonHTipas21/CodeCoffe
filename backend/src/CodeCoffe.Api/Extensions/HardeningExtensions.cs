using Serilog;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace CodeCoffe.Api.Extensions;

public static class HardeningExtensions
{
    public static WebApplicationBuilder AddObservability(this WebApplicationBuilder builder)
    {
        // Configure Serilog
        builder.Host.UseSerilog((context, loggerConfig) =>
            loggerConfig.ReadFrom.Configuration(context.Configuration));
            
        // OpenTelemetry / Prometheus metrics would be added here
        builder.Services.AddHealthChecks();
        
        return builder;
    }

    public static WebApplicationBuilder AddHardening(this WebApplicationBuilder builder)
    {
        // Rate Limiting
        builder.Services.AddRateLimiter(options => {
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.User.Identity?.Name ?? httpContext.Request.Headers.Host.ToString(),
                    factory: partition => new FixedWindowRateLimiterOptions
                    {
                        AutoReplenishment = true,
                        PermitLimit = 100,
                        QueueLimit = 0,
                        Window = TimeSpan.FromMinutes(1)
                    }));
        });

        // Redis Distributed Caching Setup
        var redisConn = builder.Configuration["ConnectionStrings:Redis"] ?? "localhost:6379";
        builder.Services.AddStackExchangeRedisCache(options => {
            options.Configuration = redisConn;
            options.InstanceName = "CodeCoffe_";
        });

        return builder;
    }
}
