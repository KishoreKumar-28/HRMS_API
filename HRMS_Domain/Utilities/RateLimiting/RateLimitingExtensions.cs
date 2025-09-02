using HRMS_Domain.Models.DTOs.ExceptionHandler;
using HRMS_Domain.Models.DTOs.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.RateLimiting
{
    public static class RateLimitingExtensions
    {
        /// <summary>
        /// Registers a set of named rate-limiting policies and a JSON 429 handler.
        /// .NET 8/9 built-in RateLimiter middleware.
        /// </summary>
        public static IServiceCollection AddHrmsRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                // ===== Common 429 JSON response =====
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.OnRejected = async (context, token) =>
                {
                    // Try to expose Retry-After (seconds) to callers
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan retryAfter))
                    {
                        context.HttpContext.Response.Headers["Retry-After"] = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
                    }

                    var http = context.HttpContext;
                    var correlationId = http.Request.Headers.TryGetValue("X-Correlation-Id", out var cid)
                        ? cid.ToString()
                        : Guid.NewGuid().ToString("n");

                    var err = new ErrorResponse
                    {
                        Title = "Too Many Requests",
                        Message = "You have sent too many requests. Please try again later.",
                        Status = StatusCodes.Status429TooManyRequests,
                        Path = http.Request.Path,
                        TraceId = http.TraceIdentifier,
                        CorrelationId = correlationId,
                        Timestamp = DateTimeOffset.UtcNow
                    };

                    http.Response.ContentType = "application/json";
                    await http.Response.WriteAsJsonAsync(err, token);
                };

                // ===== Helpers =====
                static string UserOrIpPartition(HttpContext ctx)
                    => GetUserId(ctx) ?? GetClientIp(ctx) ?? "anonymous";

                // ===== Fixed window per user/IP (e.g., 100 req / 1 minute) =====
                options.AddPolicy(PolicyNames.FixedPerUserOrIp, httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: UserOrIpPartition(httpContext),
                        factory: key => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 100,
                            Window = TimeSpan.FromMinutes(1),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        }));

                // ===== Token bucket per user/IP (smooth bursts; ~60 total, refill 30 / 30s) =====
                options.AddPolicy(PolicyNames.TokenBucketPerUserOrIp, httpContext =>
                    RateLimitPartition.GetTokenBucketLimiter(
                        partitionKey: UserOrIpPartition(httpContext),
                        factory: key => new TokenBucketRateLimiterOptions
                        {
                            TokenLimit = 60,
                            TokensPerPeriod = 30,
                            ReplenishmentPeriod = TimeSpan.FromSeconds(30),
                            AutoReplenishment = true,
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        }));

                // ===== Sliding window per IP (good for public endpoints) =====
                options.AddPolicy(PolicyNames.SlidingPerIp, httpContext =>
                    RateLimitPartition.GetSlidingWindowLimiter(
                        partitionKey: GetClientIp(httpContext) ?? "unknown-ip",
                        factory: key => new SlidingWindowRateLimiterOptions
                        {
                            PermitLimit = 80,
                            Window = TimeSpan.FromMinutes(1),
                            SegmentsPerWindow = 6,   // 10s segments
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        }));

                // ===== Concurrency limiter for heavy endpoints =====
                // Limits concurrent in-flight requests per partition and queues others
                options.AddPolicy(PolicyNames.ConcurrencyHeavy, httpContext =>
                    RateLimitPartition.GetConcurrencyLimiter(
                        partitionKey: "heavy", // single bucket for heavy endpoints
                        factory: key => new ConcurrencyLimiterOptions
                        {
                            PermitLimit = 20,        // max parallel
                            QueueLimit = 200,        // how many can wait
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                        }));
            });

            return services;
        }

    /// <summary>
    /// Adds the rate limiter middleware to the pipeline.
    /// Call early (after exception handling & before endpoints).
    ///</summary>
    public static IApplicationBuilder UseHrmsRateLimiting(this IApplicationBuilder app)
        {
            return app.UseRateLimiter();
        }

        // === Utilities ===
        private static string? GetUserId(HttpContext ctx)
        {
            // Prefer a stable user id claim if authenticated
            return ctx.User?.FindFirst("uid")?.Value
                ?? ctx.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? ctx.User?.Identity?.Name;
        }

        private static string? GetClientIp(HttpContext ctx)
        {
            // If behind a proxy/load balancer, X-Forwarded-For may be populated
            if (ctx.Request.Headers.TryGetValue("X-Forwarded-For", out var v) && !string.IsNullOrWhiteSpace(v))
            {
                var first = v.ToString().Split(',')[0].Trim();
                if (!string.IsNullOrEmpty(first)) return first;
            }
            return ctx.Connection.RemoteIpAddress?.ToString();
        }
    }
}
