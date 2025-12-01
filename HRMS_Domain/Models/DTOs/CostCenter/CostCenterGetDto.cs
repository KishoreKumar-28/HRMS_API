using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.CostCenter
{
    public class CostCenterGetDto
    {
        public long CostCenterId { get; set; }
        public string CostCenterName { get; set; } = null!;
        public string CostCenterCode { get; set; } = null!;
        public Guid CompanyId { get; set; }        
        public bool IsActive { get; set; }
    }
}
