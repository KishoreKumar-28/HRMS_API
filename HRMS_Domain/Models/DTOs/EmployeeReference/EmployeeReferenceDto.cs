using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.EmployeeReference
{
    public class EmployeeReferenceDto
    {
        public int? ReferenceId { get; set; }
        public string ReferrerName { get; set; }
        public string CompanyCollegeName { get; set; }
        public string Designation { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public int UserId { get; set; }
        public string ReasonToEdit { get; set; } = string.Empty;
    }
}
