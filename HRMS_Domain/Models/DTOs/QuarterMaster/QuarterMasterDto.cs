using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterMaster
{
    public class QuarterMasterDto
    {
        public int? Qid { get; set; }
        public string Title { get; set; } = null!;

        public string FromMonth { get; set; } = null!;

        public string EndMonth { get; set; } = null!;
    }
}
