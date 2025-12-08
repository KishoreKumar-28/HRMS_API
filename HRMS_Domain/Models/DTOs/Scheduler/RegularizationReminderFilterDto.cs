using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Scheduler
{
    public sealed class RegularizationReminderFilterDto
    {
        public DateOnly FromDate { get; set; }   
        public DateOnly ToDate { get; set; }     

        public int? UserId { get; set; }         
        public int? DepartmentId { get; set; }   
        public int? TeamId { get; set; }         
    }

}
