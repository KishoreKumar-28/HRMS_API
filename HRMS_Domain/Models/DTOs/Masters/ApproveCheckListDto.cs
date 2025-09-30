using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Masters
{
    public class ApproveCheckListDto
    {
        public short ApproveCheckListId { get; set; }

        public string CheckListName { get; set; } = null!;

        public bool IsMandatory { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }

        public long? ReasonId { get; set; }

        public Guid CompanyId { get; set; }
    }
    
}
