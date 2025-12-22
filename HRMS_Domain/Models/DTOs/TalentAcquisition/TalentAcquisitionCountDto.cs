using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
    public class TalentAcquisitionCountDto
    {
    }
    public class MRFPendingCountDto
    {
        public int MRFPendingCount { get; set; }
    }
    public class InterviewPendingCountDto
    {
        public int InterviewPendingCount { get; set; }
    }
    public class CEOPendingMRFCountDto
    {
        public int CEOPendingMRFCount { get; set; }
    }
    public class HRAssignMRFCountDto
    {
        public int HRAssignMRFCount { get; set; }
    }
    public class HRAssignmentsCountDto
    {
        public int HRAssignmentsCount { get; set; }
    }
}
