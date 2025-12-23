using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Constants
{
    public class PermissionConstants
    {
        public static class Holidays
        {
            public const string HolidayCreate = "holiday.create";
            public const string HolidayUpdate = "holiday.update";
            public const string HolidayGet = "holiday.get";
            public const string HolidayDelete = "holiday.delete";
        }
    }
}
