
namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class ApprovalsQuery
    {
        public int? ApprovalId { get; set; } = null;
        public int? ApproverId { get; set; } = null;
        public string? Decision { get; set; } = null;
    }
}
