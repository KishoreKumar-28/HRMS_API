using System.Collections.Generic;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Aggregate DTO returned by the details endpoint for an offboarding/resignation record.
    /// </summary>
    public class ResignationDetailsDto
    {
        public EmployeeOffboardDto Offboard { get; set; } = null!;

        public IEnumerable<OffboardApprovalDto> Approvals { get; set; } = new List<OffboardApprovalDto>();

        public IEnumerable<EmployeeOffboardingClearanceDto> Clearances { get; set; } = new List<EmployeeOffboardingClearanceDto>();

        public IEnumerable<ExitInterviewResponseDto> ExitInterviewResponses { get; set; } = new List<ExitInterviewResponseDto>();
    }
}
