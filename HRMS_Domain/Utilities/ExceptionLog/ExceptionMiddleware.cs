using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Net;
using System.Text.Json;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public ExceptionMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context); // Proceed to the next middleware
        }
        catch (Exception ex)
        {
            await LogExceptionToPostgresAsync(ex);

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var response = new { status = context.Response.StatusCode, error = "An internal server error occurred." };
            var json = JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(json);
        }
    }

    private async Task LogExceptionToPostgresAsync(Exception ex)
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");

        using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            @"INSERT INTO ExceptionLogs (Message, Source, StackTrace)
              VALUES (@message, @source, @stack)", conn);

        cmd.Parameters.AddWithValue("message", ex.Message ?? string.Empty);
        cmd.Parameters.AddWithValue("source", ex.Source ?? string.Empty);
        cmd.Parameters.AddWithValue("stack", ex.StackTrace ?? string.Empty);

        await cmd.ExecuteNonQueryAsync();
    }
}

