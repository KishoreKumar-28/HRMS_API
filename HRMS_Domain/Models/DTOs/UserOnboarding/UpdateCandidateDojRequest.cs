using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    /// <summary>
    /// Request DTO for updating Date of Joining (DOJ) for multiple candidates.
    /// </summary>
    public class UpdateCandidateDojRequest
    {
        /// <summary>
        /// List of Candidate IDs to update.
        /// </summary>
        [Required]
        [MinLength(1, ErrorMessage = "At least one candidate ID must be provided.")]
        public List<long> CandidateIds { get; set; } = new();

        /// <summary>
        /// The new Date of Joining to set for the candidates.
        /// </summary>
        [Required]
        [DataType(DataType.Date)]
        [Range(typeof(DateOnly), "2020-01-01", "2100-12-31", ErrorMessage = "DateOfJoining must be between 2020-01-01 and 2100-12-31.")]
        public DateOnly DateOfJoining { get; set; }
    }

    /// <summary>
    /// Request DTO for updating Date of Joining (DOJ) for a single candidate.
    /// </summary>
    public class UpdateSingleCandidateDojRequest
    {
        /// <summary>
        /// Candidate ID to update.
        /// </summary>
        [Required]
        [Range(1, long.MaxValue, ErrorMessage = "CandidateId must be a positive number.")]
        public long CandidateId { get; set; }

        /// <summary>
        /// The new Date of Joining to set for the candidate.
        /// </summary>
        [Required]
        [DataType(DataType.Date)]
        [Range(typeof(DateOnly), "2020-01-01", "2100-12-31", ErrorMessage = "DateOfJoining must be between 2020-01-01 and 2100-12-31.")]
        public DateOnly DateOfJoining { get; set; }
    }
}
