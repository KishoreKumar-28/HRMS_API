using System;

namespace HRMS_Application.Models.DTOs.Master
{
    public class IdCardTypeRequestDto
    {
        public string IdCardTypeName { get; set; } = null!;
    }

    public class IdCardTypeResponseDto
    {
        public int IdCardId { get; set; }
        public string IdCardTypeName { get; set; } = null!;
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
