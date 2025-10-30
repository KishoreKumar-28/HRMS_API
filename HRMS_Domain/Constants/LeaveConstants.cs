namespace HRMS_Domain.Constants
{
    /// <summary>
    /// Constants related to leave management
    /// </summary>
    public static class LeaveConstants
    {
        /// <summary>
        /// No carry forward of leave balance
        /// </summary>
        public const int CarryForward_None = 0;
        
        /// <summary>
        /// Carry forward on yearly basis
        /// </summary>
        public const int CarryForward_Yearly = 1;
        
        /// <summary>
        /// Carry forward on monthly basis
        /// </summary>
        public const int CarryForward_Monthly = 2;

        /// <summary>
        /// Gets the display text for a carry forward type
        /// </summary>
        public static string ToCarryForwardDisplayText(int carryForwardType)
        {
            return carryForwardType switch
            {
                CarryForward_None => "None",
                CarryForward_Yearly => "Yearly",
                CarryForward_Monthly => "Monthly",
                _ => "Unknown"
            };
        }

        /// <summary>
        /// Leave never expires
        /// </summary>
        public const int LeaveExpiry_Never = 0;
        
        /// <summary>
        /// Leave expires after specified number of days
        /// </summary>
        public const int LeaveExpiry_InDays = 1;
        
        /// <summary>
        /// Leave expires at the end of year
        /// </summary>
        public const int LeaveExpiry_EndOfYear = 2;

        /// <summary>
        /// Gets the display text for a leave expiry type
        /// </summary>
        public static string ToLeaveExpiryDisplayText(int expiryType)
        {
            return expiryType switch
            {
                LeaveExpiry_Never => "Never",
                LeaveExpiry_InDays => "In Days",
                LeaveExpiry_EndOfYear => "End of Year",
                _ => "Unknown"
            };
        }

        /// <summary>
        /// Represents the leave type code for compensatory off (Comp Off) leave.
        /// </summary>
        public const string LeaveTypeCodeCompOff = "COMP";

        /// <summary>
        /// Represents the leave type code for loss of pay (LOP) leave.
        /// </summary>
        public const string LeaveTypeCodeLossOfPay = "LOP";
    }
}
