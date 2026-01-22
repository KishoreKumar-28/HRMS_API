using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public sealed class SaveExitInterviewResponsesRequestDto
    {
        [Required]
        public long OffboardId { get; set; }

        [Required]
        public int EmpId { get; set; }

        [Required]
        [MinLength(1)]
        public List<ExitInterviewResponseDto> Responses { get; set; } = new();
    }
}
