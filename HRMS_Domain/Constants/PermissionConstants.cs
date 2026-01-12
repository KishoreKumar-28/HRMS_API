using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Constants
{
    public class PermissionConstants
    {
        public static class LeaveManagement
        {
            public const string ManageLeaveEntitlement = "leave.manage.entitlement";
            public const string LeaveActionApprover = "leave.action.approver";
            public const string LeaveActionSelf = "leave.action.self";
            public const string LeaveViewSelf = "leave.view.self";
            public const string LeaveViewTeam = "leave.view.team";
            public const string LeaveViewCompany = "leave.view.company";
            public const string ManageLeavePolicies = "leave.manage.policies";
        }

        public static class WFHManagement
        {
            public const string ManageWfhApplication = "wfh.manage.application";
            public const string WfhActionApprover = "wfh.action.approver";
            public const string WfhActionSelf = "wfh.action.self";
            public const string WfhViewSelf = "wfh.view.self";
            public const string WfhViewTeam = "wfh.view.team";
            public const string WfhViewCompany = "wfh.view.company";
            public const string ManageWfhPolicies = "wfh.manage.policies";
            public const string ViewWfhPolicies = "wfh.view.policies";
        }

        public static class Holidays
        {
            public const string HolidayCreate = "holiday.create";
            public const string HolidayUpdate = "holiday.update";
            public const string HolidayGet = "holiday.get";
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
