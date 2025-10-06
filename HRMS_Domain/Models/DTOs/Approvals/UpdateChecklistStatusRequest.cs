using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Approvals
{

    public class UpdateChecklistStatusRequest
    {
        public int ChecklistId { get; set; }
        //public int RecordId { get; set; }
        public int StatusId { get; set; }
        public int[] RecordIds { get; set; }
    }
}
