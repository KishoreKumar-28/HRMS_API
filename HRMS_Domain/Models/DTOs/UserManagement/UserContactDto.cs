using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserManagement
{
    public class ContactAddressGetDto
    {
        // Current Address
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? PinCode { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? MobileNo { get; set; }

        // Permanent Address
        public string? PermanentAddress { get; set; }
        public string? PermanentCity { get; set; }
        public string? PermanentPinCode { get; set; }
        public string? PermanentState { get; set; }
        public string? PermanentCountry { get; set; }
    }

    public class FamilyMemberGetDto
    {
        public string MemberName { get; set; } = null!;
        public string Relationship { get; set; } = null!;
        public DateTime? DateOfBirth { get; set; }
        public string? Occupation { get; set; }
        public decimal? IncomePerAnnum { get; set; }
        public bool? NomineeForPf { get; set; }
        public decimal? PfSharePercentage { get; set; }
        public bool? NomineeForGratuity { get; set; }
        public decimal? GratuitySharePercentage { get; set; }
        public bool IsDependent { get; set; }
    }

    public class UserContactFamilyDto
    {
        public ContactAddressGetDto? Contact { get; set; }
        public IEnumerable<FamilyMemberGetDto> FamilyMembers { get; set; } = new List<FamilyMemberGetDto>();
    }
}
