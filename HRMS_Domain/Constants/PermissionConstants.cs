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
            public const string HolidayView = "holiday.view";
            public const string HolidayDelete = "holiday.delete";
        }

        public static class Events
        {
            public const string EventCreate = "events.create";
            public const string EventUpdate = "events.update";
            public const string EventView = "events.view";
            public const string EventViewOwn = "events.view.own";
            public const string EventDelete = "events.delete";
        }
    }
}
