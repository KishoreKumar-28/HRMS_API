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

        public static class UserManagement
        {
            public const string UserCreate = "user.create";
            public const string UserUpdate = "user.update";
            public const string UserDelete = "user.delete";

            public const string UserViewAll = "user.view.all";
            public const string UserViewCompany = "user.view.company";
            public const string UserViewTeam = "user.view.team";
            public const string UserViewSelf = "user.view.self";
            public const string UserViewReportingHead = "user.view.reportinghead";

        }

    }
}
