using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.CertificationCourse
{
    public class CertificationCourseGetDto
    {
        public int CourseId { get; set; }
        public string CertificationCourseName { get; set; }
        public bool IsCertification { get; set; }
        public string Institute { get; set; }
        public string InstituteName { get; set; }
        public string? ValidUpto { get; set; }
        public string? YearOfPassing { get; set; }
        public string CourseAppraisal { get; set; }
        public int? StatusId { get; set; }
        public string StatusName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool? IsActive { get; set; }
        public string CreatedByName { get; set; }
        public string EditedByName { get; set; }
        public string UserName { get; set; }
    }
}
