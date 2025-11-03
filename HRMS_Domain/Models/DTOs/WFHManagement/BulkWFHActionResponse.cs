namespace HRMS_Domain.Models.DTOs.WFHManagement
{
    /// <summary>
    /// Represents the response for bulk work-from-home actions, including processed and failed transaction IDs.
    /// </summary>
    public class BulkWFHActionResponse
    {

        /// <summary>
        /// Indicates if the bulk action was overall successful (no critical failures).
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// List of successfully processed work-from-home transaction IDs.
        /// </summary>
        public List<long> ProcessedIds { get; set; } = new();

        /// <summary>
        /// List of failed work-from-home transaction IDs.
        /// </summary>
        public List<long> FailedIds { get; set; } = new();

        /// <summary>
        /// Optional message providing details about the operation.
        /// </summary>
        public string? Message { get; set; }
    }
}
