namespace HRMS_Domain.Models.DTOs.Response
{
    /// <summary>
    /// Represents the response for bulk leave actions, including processed and failed transaction IDs.
    /// </summary>
    public class BulkLeaveActionResponse
    {
        /// <summary>
        /// Indicates if the bulk action was overall successful (no critical failures).
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// List of successfully processed leave transaction IDs.
        /// </summary>
        public List<long> ProcessedIds { get; set; } = new();

        /// <summary>
        /// List of failed leave transaction IDs.
        /// </summary>
        public List<long> FailedIds { get; set; } = new();

        /// <summary>
        /// Optional message providing details about the operation.
        /// </summary>
        public string? Message { get; set; }
    }
}
