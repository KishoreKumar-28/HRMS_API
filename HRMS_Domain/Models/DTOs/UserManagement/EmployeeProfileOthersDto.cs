using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Models.DTOs.EmployeeReference;
using HRMS_Domain.Models.DTOs.IdentificationDetail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserManagement
{
    public class EmployeeProfileOthersDto
    {
        public List<EmployeeReferenceGetDto> References { get; set; } = new();
        public List<EmployeeBankInfoGetDto> BankInfos { get; set; } = new();
        public List<IdentificationDetailGetDto> Identifications { get; set; } = new(); // ✅ NEW
    }
}
