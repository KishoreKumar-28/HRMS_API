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
            public const string UserViewTeamAppraisal = "user.view.team.appraisal";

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

        public static class TalentAcquisition
        {
            public const string PanelMasterManage = "talent.panelmaster.manage";
            public const string MRFPrefixManage = "talent.mrfprefix.manage";

        }
        public static class AttendanceReport
        {
            public const string ListViewAll = "attendance.report.listview.all";
            public const string ListViewTeam = "attendance.report.listview.team";
            public const string ListViewOwn = "attendance.report.listview.own";
            public const string SummaryViewAll = "attendance.report.summaryview.all";
            public const string SummaryViewTeam = "attendance.report.summaryview.team";
            public const string SummaryViewOwn = "attendance.report.summaryview.own";
            public const string LateViewAll = "attendance.report.lateview.all";
            public const string LateViewTeam = "attendance.report.lateview.team";
        }
        public static class Attendance
        {
            public const string ViewMasters = "attendance.masters.view";
            public const string ManageMasters = "attendance.masters.manage";

            public const string PunchesUse = "attendance.punches.use";
            public const string PunchesView = "attendance.punches.view";

            public const string ViewPolicies = "attendance.policies.view";
            public const string ManagePolicies = "attendance.policies.manage";

            public const string RegularizationView = "attendance.regularization.view";
            public const string RegularizationViewOwn = "attendance.regularization.view.own";
            public const string RegularizationViewTeam = "attendance.regularization.view.team";
            public const string RegularizationApply = "attendance.regularization.apply";
            public const string RegularizationReview = "attendance.regularization.review";
            public const string RegularizationReviewTeam = "attendance.regularization.review.team";

            public const string EmployeePolicyView = "attendance.employee-policy.view";
            public const string EmployeePolicyManage = "attendance.employee-policy.manage";

            public const string ManualScheduler = "attendance.scheduler";
        }
        public static class Company
        {
            public const string ManageConfig = "company.manage.config";
            public const string ViewConfig = "company.view.config";
        }
        public static class PermissionsManagement
        {
            public const string ManagePermissions = "permissions.manage";
        }
        public static class NotificationConfiguration
        {
            public const string NotificationConfigurationManage = "notification.configuration.manage";
        }
        public static class EmailConfiguration
        {
            public const string EmailConfigManage = "email.configuration.manage";
        }
        public static class ShiftPermissions
        {
            public const string ShiftManagerViewTeam = "shift.viewteam";
        }

        public static class GlobalMasters
        {
            public const string MastersManage = "global.masters.manage";
        }
          
    }
}
