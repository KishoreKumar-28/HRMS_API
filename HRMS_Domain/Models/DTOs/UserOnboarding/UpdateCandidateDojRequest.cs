using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    /// <summary>
    /// Request DTO for updating Date of Joining (DOJ) for multiple candidates.
    /// </summary>
    public class UpdateCandidateDojRequest
    {
        /// <summary>
        /// List of candidate IDs to update.
        /// </summary>
        [Required]
        public List<long> CandidateIds { get; set; } = new();

        /// <summary>
        /// The new Date of Joining to set for the candidates.
        /// </summary>
        [Required]
        public DateOnly DateOfJoining { get; set; }
    }
}
