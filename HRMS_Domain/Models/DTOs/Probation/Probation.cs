using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Probation
{
    public class ProbationCreateDto
    {
        public int UserId { get; set; }
        public DateOnly ProbationStartDate { get; set; }
        public DateOnly ProbationEndDate { get; set; }
    }
    public class ProbationHrApprovalDto
    {
        public int ProbationId { get; set; }

        /// <summary>
        /// Status selected by HR (Approved / OnHold / Rejected)
        /// </summary>
        public int HrStatusId { get; set; }

        /// <summary>
        /// HR remarks or reason (UI reason box)
        /// </summary>
        public string? Remarks { get; set; }
    }

    public class ProbationManagerDecisionDto
    {
        public int ProbationId { get; set; }
        public int ManagerStatusId { get; set; }
        public DateOnly? ExtendedTill { get; set; }
        public string? Remarks { get; set; }
    
    }
    public class ProbationDashboardCountDto
    {
        public int TotalCount { get; set; }
        public int HrPendingCount { get; set; }
        public int ManagerPendingCount { get; set; }
        public int ConfirmedCount { get; set; }
        public int OnHoldCount { get; set; }
        public int RejectedCount { get; set; }
    }
}
