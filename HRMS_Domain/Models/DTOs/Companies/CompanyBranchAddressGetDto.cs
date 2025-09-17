using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Companies
{
    public class CompanyBranchAddressGetDto
    {
        public short BranchAddressId { get; set; }
        public short? FlatNo { get; set; }
        public string? BlockName { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Pincode { get; set; }
        public string CreatedByName { get; set; }
        public string? EditedByName { get; set; }
    }
}
