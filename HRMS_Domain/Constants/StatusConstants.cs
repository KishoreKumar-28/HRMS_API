using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Constants
{
   public static class StatusConstants
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
        public const string Initiate = "Initiate";
        public const string Selected = "Selected";
        public const string OnHold = "OnHold";
        public const string Completed = "Completed";
        public const string Closed = "Closed";
        public const string PendingWithManager = "Pending with Manager";
        public const string RejectedByManager = "Rejected by Manager";
        public const string PendingDeptHead = "Pending Dept Head";
        public const string PendingHR = "Pending HR";
        public const string PendingFinance = "Pending Finance";
        public const string Provided = "Provided";
        public const string Released = "Released";
        public const string Accepted = "Accepted";
        public const string Expired = "Expired";
    }
    public static class PayrollStatus
    {
        public const string Draft = "Draft";
        public const string Finalized = "Finalized";
    }
}
