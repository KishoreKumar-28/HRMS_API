using HRMS_Domain.Models.DTOs.Biometric;

namespace HRMS_Domain.Models.DTOs.Response
{
    /// <summary>
    /// Represents the result of a biometric report generation operation.
    /// Contains status, metadata, and the actual report data.
    /// </summary>
    public class BiometricReportResponse
    {
        /// <summary>
        /// Gets or sets a value indicating whether the operation was successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets a descriptive message about the operation result.
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the list of validation or error messages.
        /// </summary>
        public List<string> Errors { get; set; } = new();

        /// <summary>
        /// Gets or sets the total number of records returned.
        /// </summary>
        public int TotalRecords { get; set; }

        /// <summary>
        /// Gets or sets the actual start date used in the query.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the actual end date used in the query.
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets the list of employee codes queried.
        /// </summary>
        public List<string> EmployeeCodes { get; set; } = new();

        /// <summary>
        /// Gets or sets the date range in days.
        /// </summary>
        public double DateRangeDays { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the report was generated.
        /// </summary>
        public DateTime GeneratedAt { get; set; }

        /// <summary>
        /// Gets or sets the biometric punch data.
        /// </summary>
        public List<HRMS_Domain.Models.DTOs.Biometric.BiometricPunchDto> Data { get; set; } = new();

        /// <summary>
        /// Creates a successful response with data.
        /// </summary>
        public static BiometricReportResponse CreateSuccess(
            List<HRMS_Domain.Models.DTOs.Biometric.BiometricPunchDto> data,
            DateTime startDate,
            DateTime endDate,
            List<string> employeeCodes)
        {
            return new BiometricReportResponse
            {
                Success = true,
                Message = $"Successfully retrieved {data.Count} biometric punch record(s).",
                TotalRecords = data.Count,
                StartDate = startDate,
                EndDate = endDate,
                EmployeeCodes = employeeCodes,
                DateRangeDays = (endDate - startDate).TotalDays,
                GeneratedAt = DateTime.UtcNow,
                Data = data,
                Errors = new List<string>()
            };
        }

        /// <summary>
        /// Creates a failure response with validation errors.
        /// </summary>
        public static BiometricReportResponse CreateFailure(string message, List<string> errors)
        {
            return new BiometricReportResponse
            {
                Success = false,
                Message = message,
                Errors = errors,
                TotalRecords = 0,
                Data = new List<BiometricPunchDto>(),
                GeneratedAt = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Creates a failure response with a single error.
        /// </summary>
        public static BiometricReportResponse CreateFailure(string message, string error)
        {
            return CreateFailure(message, new List<string> { error });
        }
    }
}
