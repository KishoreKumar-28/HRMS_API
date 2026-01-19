using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Constants
{
    public static class AttendanceConstants
    {
        public const string Present = "PRESENT";
        public const string Absent = "ABSENT";
        public const string Leave = "LEAVE";
        public const string CasualLeave = "CASUAL_LEAVE";
        public const string FirstHalf = "FIRST_HALF";
        public const string SecondHalf = "SECOND_HALF";
        public const string HalfDay = "HALF_DAY";
        public const string Holiday = "HOLIDAY";
        public const string WeekOff = "WEEK_OFF";
        public const string Today = "TODAY";
        public const string WeekOffCode = "WO";
        public const string Upcoming = "UPCOMING";
        public const string ModeWeb = "WEB_PORTAL";
        public const string PTCheckIn = "CHECK_IN";
        public const string PTCheckOut = "CHECK_OUT";
        public const string PTBreakOut = "BREAK_OUT";
        public const string PTBreakIn = "BREAK_IN";
        public const string Pending = "PENDING";
        public const string Approved = "APPROVED";
        public const string Rejected = "REJECTED";
        public const string Expired = "EXPIRED";
        public const string Joined = "JOINED";
        public const string Mixed = "MIXED";
        public const string WorkFromHome = "WORK_FROM_HOME";
        public const string SickLeave = "SICK_LEAVE";
        public const string MarriageLeave = "MARRIAGE_LEAVE";
        public const string PaternityLeave = "PATERNITY_LEAVE";
        public const string MaternityLeave = "MATERNITY_LEAVE";
        public const string CompOff = "COMPENSATORY_OFF";
    }
    public static class HolidayTypeConstants
    {
        public const string NationalHoliday = "National Holiday";
        public const string RegionalHoliday = "Regional Holiday";
        public const string OptionalHoliday = "Optional Holiday";
    }
}
