using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Constants
{
    /// <summary>
    /// Notification action types for frontend routing.
    /// Frontend apps use these to determine which screen to open.
    /// </summary>
    public static class NotificationActions
    {
        // Attendance Regularization
        public const string REGULARIZATION_REVIEW = "APPROVE_REGULARIZATION_REQUEST";
        public const string REGULARIZATION_VIEW = "REGULARIZATION_VIEW";
        public const string HOME_WHATS_NEW = "HOME_WHATS_NEW";
        public const string WORKFORCE_PENDING_APPROVALS = "WORKFORCE_PENDING_APPROVALS";
        public const string VIEW_PROFILE = "VIEW_PROFILE";

        // Compensatory off
        public const string COMPOFF_REVIEW = "APPROVE_COMP_OFF";
        public const string COMPOFF_VIEW = "VIEW_COMP_OFF";


        // Leave
        public const string APPROVE_LEAVE = "APPROVE_LEAVE";
        public const string LEAVE_APPLICATION_VIEW = "LEAVE_APPLICATION_VIEW";

        //MRF
        public const string MRF_APPROVAL = "APPROVE_MRF";
        public const string RECRUITMENT_ASSIGN_MRF = "RECRUITMENT_ASSIGN_MRF";
        public const string RECRUITMENT_CANDIDATE_SCREENING = "RECRUITMENT_CANDIDATE_SCREENING";
        // Work From Home
        public const string APPROVE_WFH = "APPROVE_WFH";
        public const string WFH_APPLICATION_VIEW = "WFH_APPLICATION_VIEW";
    }
}
