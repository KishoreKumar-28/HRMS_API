using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class WhatsNewDto
    {
        public string Section { get; set; }
        public string UserName { get; set; }
        public string ProfileImage { get; set; }
        public string Designation { get; set; }
        public DateOnly? EventDate { get; set; }
        public string ExtraInfo { get; set; }
    }
}
