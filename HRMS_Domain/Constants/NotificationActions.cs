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
        public const string REGULARIZATION_REVIEW = "REGULARIZATION_REVIEW";
        public const string REGULARIZATION_VIEW = "REGULARIZATION_VIEW";

        // Compensatory off
        public const string COMPOFF_REVIEW = "COMPOFF_REVIEW";
        public const string COMPOFF_VIEW = "COMPOFF_VIEW";

    }
}
