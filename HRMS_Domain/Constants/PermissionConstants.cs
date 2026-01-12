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

        public static class GlobalMasters
        {
            public const string GlobalManageMasters = "global.masters.manage";
            public const string ManageLeaveTypesMasters = "global.masters.manage.leavetypes";
            public const string ManageEmployeeGradeMasters = "global.masters.manage.employeegrades";
            public const string ManageEmployeeTypesMasters = "global.masters.manage.employeetypes";
            public const string ManageEmployeeBandMasters = "global.masters.manage.employeebands";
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

            public const string UserProfileCreate = "userprofile.create";
            public const string UserProfileCreateSelf = "userprofile.create.self";
            public const string UserProfileUpdate = "userprofile.update";
            public const string UserProfileUpdateSelf = "userprofile.update.self";
            public const string UserProfileDelete = "userprofile.delete";
            public const string UserProfileDeleteSelf = "userprofile.delete.self";
            public const string UserProfileViewAll = "userprofile.view.all";
            public const string UserProfileViewCompany = "userprofile.view.company";
            public const string UserProfileViewTeam = "userprofile.view.team";
            public const string UserProfileViewSelf = "userprofile.view.self";

        }

        public class KnowledgeBase
        {
            public const string KBMasterCreate = "knowledgebase.master.create";
            public const string KBMasterUpdate = "knowledgebase.master.update";
            public const string KBMasterViewCompany= "knowledgebase.master.view.company";
            public const string KBMasterView= "knowledgebase.master.view";

            public const string KBDataCreate = "knowledgebase.data.create";
            public const string KBDataUpdate = "knowledgebase.data.update";
            public const string KBDataViewCompany = "knowledgebase.data.view.company";
            public const string KBDataView = "knowledgebase.data.view";
        }

        public class Onboarding
        {
            public const string DocumentsManage = "onboarding.documents.manage";
            public const string DocumentsOwn = "onboarding.documents.manage.own";
            public const string DocumentsView = "onboarding.documents.view";           
        }

        public class TalentAcquisition
        {
            public const string PanelMasterManage = "talent.panelmaster.manage";
            public const string MRFPrefixManage = "talent.mrfprefix.manage";

        }
    }
}
