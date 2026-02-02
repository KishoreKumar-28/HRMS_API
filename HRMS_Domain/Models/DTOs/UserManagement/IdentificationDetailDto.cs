using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.IdentificationDetail
{
    public class IdentificationDetailDto
    {
        
        public int UserId { get; set; }

        public string PanNo { get; set; } = null!;
        public string NameAsPerPanNo { get; set; } = null!;
        public string? PanFileName { get; set; }

        public string AadharNo { get; set; } = null!;
        public string NameAsPerAadhar { get; set; } = null!;
        public string? AadharFileName { get; set; }
        public string? AadharFileUrl { get; set; }
        public string? PanFileUrl { get; set; }
        public string? Pfno { get; set; }
        public string? Esino { get; set; }
        public string? ElectionCardNo { get; set; }
        public string? RationCardNo { get; set; }
        public string? NationalPopulationRegister { get; set; }
        public bool? IsAdharVerified { get; set; }
        public string? UAN { get; set; }


    }
    public class UpdateIdentificationDetailDto
    {
        public int IdentificationId { get; set; }
        public int UserId { get; set; }
        public string? PanNo { get; set; }
        public string? NameAsPerPanNo { get; set; }
        public string? PanFileName { get; set; }
        public string? AadharNo { get; set; }
        public string? AadharFileUrl { get; set; }
        public string? PanFileUrl { get; set; }
        public string? NameAsPerAadhar { get; set; }
        public string? AadharFileName { get; set; }
        public string? Pfno { get; set; }
        public string? Esino { get; set; }
        public string? ElectionCardNo { get; set; }
        public string? RationCardNo { get; set; }
        public string? NationalPopulationRegister { get; set; }
        public bool? IsAdharVerified { get; set; }
        public string? UAN { get; set; }
        public string? ReasonToEdit { get; set; }
    }

    public class IdentificationDetailGetDto
    {
        public int IdentificationId { get; set; }
        public int UserId { get; set; }

        public string PanNo { get; set; } = null!;
        public string NameAsPerPanNo { get; set; } = null!;
        public string? PanFileName { get; set; }

        public string AadharNo { get; set; } = null!;
        public string NameAsPerAadhar { get; set; } = null!;
        public string? AadharFileName { get; set; }
        public string? AadharFileUrl { get; set; }
        public string? PanFileUrl { get; set; }
        public string? Pfno { get; set; }
        public string? Esino { get; set; }
        public string? ElectionCardNo { get; set; }
        public string? RationCardNo { get; set; }
        public string? NationalPopulationRegister { get; set; }
        public bool? IsAdharVerified { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool IsActive { get; set; }
        public string? UAN { get; set; }
        public string? CreatedByName { get; set; }
        public string? EditedByName { get; set; }
        public string? UserName { get; set; }
    }
}
