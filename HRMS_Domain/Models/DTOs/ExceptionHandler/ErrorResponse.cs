using System.Text.Json.Serialization;

namespace HRMS_Domain.Models.DTOs.ExceptionHandler
{
    public sealed class ErrorResponse
    {
        public string Title { get; init; } = "Error";
        public string Message { get; init; } = "An unexpected error occurred.";
        public int Status { get; init; } = 500;
        public string Path { get; init; } = "/";
        public string TraceId { get; init; } = "";
        public string? CorrelationId { get; init; }
        public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
        public IDictionary<string, string[]>? Errors { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Details { get; init; }
    }
}
