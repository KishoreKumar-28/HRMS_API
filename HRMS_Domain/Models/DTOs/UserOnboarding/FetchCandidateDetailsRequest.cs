using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    /// <summary>
    /// Request DTO for fetching candidate details to create workforce user.
    /// </summary>
    public class FetchCandidateDetailsRequest
    {
        /// <summary>
        /// Candidate ID to fetch details for workforce creation.
        /// </summary>
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "CandidateId must be a positive number.")]
        public int CandidateId { get; set; }
    }
}