using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Companies
{
    public class BranchAddressDto
    {
        public Guid CompanyId { get; set; }
        public string BranchName { get; set; }

        public short? BranchAddressId { get; set; }

        public short BranchId { get; set; }

        public string? FlatNo { get; set; }

        public string? BlockName { get; set; }

        public string? Address { get; set; }

        public short? CityId { get; set; }

        public short? StateId { get; set; }

        public short? CountryId { get; set; }


        public long? Pincode { get; set; }
        
    }
}
