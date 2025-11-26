using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Utilities.Pagination
{
    /// <summary>
    /// Represents pagination parameters for paged queries.
    /// </summary>
    public class PaginationQuery
    {
        /// <summary>
        /// Gets or sets the page number (must be greater than 0).
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be greater than 0.")]
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// Gets or sets the page size (must be between 1 and 100).
        /// </summary>
        [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
        public int PageSize { get; set; } = 10;
    }
}
