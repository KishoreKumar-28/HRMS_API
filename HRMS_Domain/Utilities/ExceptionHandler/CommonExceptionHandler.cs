using HRMS_Domain.Models.DTOs;
using HRMS_Domain.Models.DTOs.ExceptionHandler;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using SendGrid.Helpers.Errors.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Net;
using System.Security;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.ExceptionHandling
{
    /// <summary>
    /// Centralized exception handler that maps framework/domain exceptions into
    /// consistent HTTP responses + logs both via ILogger and AppLogger (NLog + Blob).
    /// </summary>
    public sealed class CommonExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<CommonExceptionHandler> _logger;
        private readonly IWebHostEnvironment _env;

        public CommonExceptionHandler(ILogger<CommonExceptionHandler> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
        {
            var status = MapStatusCode(exception);
            var title = MapTitle(exception, status);

            // correlation id (passthrough or generate)
            var correlationId = context.Request.Headers.TryGetValue("X-Correlation-Id", out var cid)
                ? cid.ToString()
                : Guid.NewGuid().ToString("n");

            var response = new ErrorResponse
            {
                Title = title,
                Message = exception.Message,
                Status = (int)status,
                Path = context.Request.GetDisplayUrl(),
                TraceId = context.TraceIdentifier,
                CorrelationId = correlationId,
                Timestamp = DateTimeOffset.UtcNow,
                Details = _env.IsDevelopment() ? exception.ToString() : null,
                Errors = exception is ValidationException vex
                    ? new Dictionary<string, string[]> { ["Validation"] = new[] { vex.Message } }
                    : null
            };

            // Log via ILogger (structured for console/monitoring sinks)
            _logger.LogError(exception,
                "Unhandled exception | Status: {Status} | Title: {Title} | CorrelationId: {CorrelationId} | Path: {Path}",
                (int)status, title, correlationId, context.Request.Path);

            // Log via AppLogger (NLog + Blob sync)
            AppLogger.Error(
                $"[GlobalExceptionHandler] {title} ({(int)status}) | CorrelationId={correlationId} | Path={context.Request.Path} | TraceId={context.TraceIdentifier}",
                exception);

            context.Response.StatusCode = response.Status;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(response, ct);

            return true;
        }

        private static HttpStatusCode MapStatusCode(Exception ex) => ex switch
        {
            // 400 Bad Request
            ArgumentNullException or ArgumentException or FormatException or InvalidCastException
                or OverflowException or IndexOutOfRangeException or BadRequestException => HttpStatusCode.BadRequest,

            // 401 Unauthorized
            UnauthorizedAccessException => HttpStatusCode.Unauthorized,

            // 403 Forbidden
            SecurityException or ForbiddenException => HttpStatusCode.Forbidden,
           
            // 404 Not Found
            KeyNotFoundException or FileNotFoundException or DirectoryNotFoundException => HttpStatusCode.NotFound,

            // 405 Method Not Allowed
            NotSupportedException => HttpStatusCode.MethodNotAllowed,

            // 408 Request Timeout / client cancelled
            TimeoutException or TaskCanceledException or OperationCanceledException => HttpStatusCode.RequestTimeout,

            // 409 Conflict
            InvalidOperationException => HttpStatusCode.Conflict,

            // 415/400 bad payload
            JsonException => HttpStatusCode.BadRequest,

            // 422 Unprocessable Entity
            ValidationException => (HttpStatusCode)422,

            TooManyRequestsException => (HttpStatusCode)429,

            // Downstream HTTP
            HttpRequestException hre when hre.StatusCode.HasValue => hre.StatusCode.Value,
            HttpRequestException => HttpStatusCode.BadGateway,

            // PostgreSQL (Npgsql) common cases
            PostgresException pgEx when pgEx.SqlState == "23505" /* unique_violation */ => HttpStatusCode.Conflict,
            PostgresException pgEx when pgEx.SqlState == "23503" /* foreign_key_violation */ => HttpStatusCode.Conflict,
            PostgresException pgEx when pgEx.SqlState == "23502" /* not_null_violation */ => HttpStatusCode.BadRequest,
            PostgresException pgEx when pgEx.SqlState == "42P01" /* undefined_table */ => HttpStatusCode.NotFound,
            PostgresException pgEx when pgEx.SqlState == "57014" /* query_canceled */ => HttpStatusCode.RequestTimeout,
            PostgresException => HttpStatusCode.InternalServerError,

            // 501 Not Implemented
            NotImplementedException => HttpStatusCode.NotImplemented,

            _ => HttpStatusCode.InternalServerError
        };

        private static string MapTitle(Exception ex, HttpStatusCode status) => status switch
        {
            HttpStatusCode.BadRequest => "Bad Request",
            HttpStatusCode.Unauthorized => "Unauthorized",
            HttpStatusCode.Forbidden => "Forbidden",
            HttpStatusCode.NotFound => "Not Found",
            HttpStatusCode.MethodNotAllowed => "Method Not Allowed",
            HttpStatusCode.RequestTimeout => "Request Timeout",
            HttpStatusCode.Conflict => "Conflict",
            HttpStatusCode.BadGateway => "Bad Gateway",
            HttpStatusCode.NotImplemented => "Not Implemented",
            HttpStatusCode.TooManyRequests => "Too Many Requests",
            _ when ex is PostgresException => "Database Error",
            _ => "Internal Server Error"
        };
    }
}
