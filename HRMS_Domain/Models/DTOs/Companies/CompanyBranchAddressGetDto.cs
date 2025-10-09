using HRMS_Domain.Models.DTOs.Masters;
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
        public string? FlatNo { get; set; }
        public string? BlockName { get; set; }
        public string? Address { get; set; }        
        public CityDto? City { get; set; }        
        public StateDto? State { get; set; }        
        public CountryDto? Country { get; set; }
        public string? Pincode { get; set; }
        public string CreatedByName { get; set; }
        public string? EditedByName { get; set; }
    }
}
