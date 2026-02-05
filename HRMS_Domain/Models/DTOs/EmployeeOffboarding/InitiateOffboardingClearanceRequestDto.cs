using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class InitiateOffboardingClearanceRequestDto
    {
        [Required]
        public long OffboardId { get; set; }

		public int? ClearanceTypeId { get; set; }
    }
}
