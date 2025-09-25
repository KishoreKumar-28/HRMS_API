using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.EmployeeBank
{
    public class EmployeeBankInfoGetDto
    {
        public int BankInfoId { get; set; }
        public int UserId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string PaymentTransaction { get; set; } = null!;
        public string Ifsccode { get; set; } = null!;
        public string BranchName { get; set; } = null!;
        public string BankAccountName { get; set; } = null!;
        public string BankAccountNo { get; set; } = null!;
        public string AccountName { get; set; } = null!;
        public string AttachmentFilePath { get; set; } = null!;
        public string? AttachmentFilePathName { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public string CreatedByUserName { get; set; } = null!;
        public string? EditedByUserName { get; set; }
        public string UserName { get; set; } = null!;
        public string? ReasonText { get; set; }
        public bool? IsActive { get; set; }
    }
}
