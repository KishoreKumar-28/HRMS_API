using DocumentFormat.OpenXml.Office2010.PowerPoint;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Masters
{
    public class CountryDto
    {
        public short CountryId { get; set; }
        public string CountryName { get; set; } = null!;
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }
    public class StateDto
    {
        public short StateId { get; set; }
        public string StateName { get; set; } = null!;
        public short? CountryId { get; set; }
        public string CountryName { get; set; } = null!;
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }

    public class CityDto
    {
        public short CityId { get; set; }
        public string CityName { get; set; } = null!;
        public short? StateId { get; set; }
        public string StateName { get; set; } = null!;
        public short? CountryId { get; set; }
        public string CountryName { get; set; } = null!;
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }
    public class DepartmentDto
    {
        public short DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
        public Guid CompanyId { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }
    public class DesignationDto
    {
        public short DesignationId { get; set; }
        public string DesignationName { get; set; } = null!;
        public Guid CompanyId { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }
    public class LanguageDto
    {
        public short LanguageId { get; set; }
        public string LanguageName { get; set; } = null!;
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }
    public class TeamDto
    {
        public short TeamId { get; set; }
        public string TeamName { get; set; } = null!;
        public short DepartmentId { get; set; }
        public Guid CompanyId { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }
    public class AchievementTypeDto
    {
        public int AchievementTypeId { get; set; }
        public string TypeName { get; set; } = null!;
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }
    public class ShiftTypeDto
    {
        public int ShiftTypeId { get; set; }
        public string ShiftTypeName { get; set; } = null!;
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }


}
