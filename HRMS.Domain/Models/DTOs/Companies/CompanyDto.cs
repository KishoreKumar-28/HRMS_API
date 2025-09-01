using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Companies
{
    public class CompanyDto
    {
        public string Name { get; set; } = null!;
        public bool? IsActive { get; set; }
        public int? AddedBy { get; set; }
    }
}
