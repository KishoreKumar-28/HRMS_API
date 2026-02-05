using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Constants
{
    public class PermissionConstants
    {
        /// <summary>
        /// Permission keys related to leave management actions and visibility.
        /// </summary>
        public static class LeaveManagement
        {
            /// <summary>Grants access to view the requesting user's own leave entitlements.</summary>
            public const string LeaveEntitlementViewSelf = "leave.entitlement.view.self";

            /// <summary>Grants access to view leave entitlements for the user's reporting team.</summary>
            public const string LeaveEntitlementViewTeam = "leave.entitlement.view.team";

            /// <summary>Grants access to view leave entitlements across the company.</summary>
            public const string LeaveEntitlementViewCompany = "leave.entitlement.view.company";

            /// <summary>Grants access to credit/update leave entitlements.</summary>
            public const string ManageLeaveEntitlement = "leave.manage.entitlement";

            /// <summary>Grants access for approvers/managers to approve/reject leave requests.</summary>
            public const string LeaveActionApprover = "leave.action.approver";

            /// <summary>Grants access for employees to apply/withdraw/revoke their own leave requests.</summary>
            public const string LeaveActionSelf = "leave.action.self";

            /// <summary>Grants access to view the requesting user's own leave transactions.</summary>
            public const string LeaveViewSelf = "leave.view.self";

            /// <summary>Grants access to view leave transactions for the user's reporting team.</summary>
            public const string LeaveViewTeam = "leave.view.team";

            /// <summary>Grants access to view leave transactions across the company.</summary>
            public const string LeaveViewCompany = "leave.view.company";

            /// <summary>Grants access to create/update/delete leave policies.</summary>
            public const string ManageLeavePolicies = "leave.manage.policies";

            /// <summary>Grants access to apply leave on behalf of other employees (proxy apply/withdraw).</summary>
            public const string LeaveActionSelfOverride = "leave.action.self.override";

            /// <summary>Grants access to perform leave actions (approve/reject/revoke) on behalf of other employees.</summary>
            public const string LeaveActionApproverOverride = "leave.action.approver.override";
        }

        /// <summary>
        /// Permission keys related to work-from-home (WFH) requests and WFH policy management.
        /// </summary>
        public static class WFHManagement
        {
            /// <summary>Grants access to manage WFH entitlements/applications (administrative operations).</summary>
            public const string ManageWfhApplication = "wfh.manage.application";

            /// <summary>Grants access for approvers/managers to approve/reject WFH requests.</summary>
            public const string WfhActionApprover = "wfh.action.approver";

            /// <summary>Grants access for employees to apply/withdraw/revoke their own WFH requests.</summary>
            public const string WfhActionSelf = "wfh.action.self";

            /// <summary>Grants access to apply/withdraw WFH on behalf of other employees (proxy).</summary>
            public const string WfhActionSelfOverride = "wfh.action.self.override";

            /// <summary>Grants access to approve/reject/revoke WFH on behalf of other employees (override).</summary>
            public const string WfhActionApproverOverride = "wfh.action.approver.override";

            /// <summary>Grants access to view the requesting user's own WFH transactions.</summary>
            public const string WfhViewSelf = "wfh.view.self";

            /// <summary>Grants access to view WFH transactions for the user's reporting team.</summary>
            public const string WfhViewTeam = "wfh.view.team";

            /// <summary>Grants access to view WFH transactions across the company.</summary>
            public const string WfhViewCompany = "wfh.view.company";

            /// <summary>Grants access to create/update/delete WFH policies.</summary>
            public const string ManageWfhPolicies = "wfh.manage.policies";

            /// <summary>Grants access to view WFH policy configuration.</summary>
            public const string ViewWfhPolicies = "wfh.view.policies";
        }

        /// <summary>
        /// Permission keys related to global master data configuration.
        /// </summary>
        public static class GlobalMasters
        {
            /// <summary>Grants access to manage global master data.</summary>
            public const string MastersManage = "global.masters.manage";
            /// <summary>Grants access to create/update/delete leave type masters.</summary>
            public const string ManageLeaveTypesMasters = "global.masters.manage.leavetypes";
            /// <summary>Grants access to create/update/delete employee grade masters.</summary>
            public const string ManageEmployeeGradeMasters = "global.masters.manage.employeegrades";
            /// <summary>Grants access to create/update/delete employee type masters.</summary>
            public const string ManageEmployeeTypesMasters = "global.masters.manage.employeetypes";
            /// <summary>Grants access to create/update/delete employee band masters.</summary>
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

        public static class EventTemplates
        {
            public const string EventTemplateCreate = "eventtemplate.create";
            public const string EventTemplateUpdate = "eventtemplate.update";
            public const string EventTemplateView = "eventtemplate.view";
            public const string EventTemplateDelete = "eventtemplate.delete";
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
            public const string KBMasterViewCompany = "knowledgebase.master.view.company";
            public const string KBMasterView = "knowledgebase.master.view";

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
            public const string MRFCreate = "talent.mrf.create";// To add
            public const string MRFDelete = "talent.mrf.delete";
            public const string MRFView = "talent.mrf.view";
            public const string MRFViewSelf = "talent.mrf.view.self";
            public const string MRFViewApproved = "talent.mrf.view.approved"; // To add

            public const string MRFApprove = "talent.mrf.approve";
            public const string MRFReject = "talent.mrf.reject";
            public const string MRFHold = "talent.mrf.onhold";

            public const string MRFAssign = "talent.mrf.assign";
            public const string MRFReAssign = "talent.mrf.reassign";
            public const string Allocation = "talent.allocation"; // To add
            public const string AllocationSelf = "talent.allocation.self";// To add

            public const string MyCandidate = "talent.my.candidate"; // To Add
            public const string MRFCandidate = "talent.mrf.candidate";
            public const string CandidateCreate = "talent.candidate.create";// To Add
            public const string CandidateDelete = "talent.candidate.delete";// To Add
            public const string CandidateAction = "talent.candidate.action";
            public const string ScheduleInterview = "talent.schedule.interview";

            public const string PanelMasterManage = "talent.panelmaster.manage";
            public const string MRFPrefixManage = "talent.mrfprefix.manage";

            public const string MRFExecutive= "talent.mrf.executive";// To add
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
            public const string StatutoryView = "attendance.report.statutoryreport.view";
        }

        public static class Attendance
        {
            public const string ViewMasters = "attendance.masters.view";
            public const string ManageMasters = "attendance.masters.manage";

            public const string PunchesWork = "attendance.punches.work";
            public const string PunchesBreak = "attendance.punches.break";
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
            public const string ManualOverride = "attendance.manual.override";
            public const string Freeze = "attendance.freeze";
            public const string Unfreeze = "attendance.unfreeze";
            public const string FreezeView = "attendance.freeze.view";

            public const string CompOffViewSelf = "attendance.compoff.view.self";
            public const string CompOffViewTeam = "attendance.compoff.view.team";
            public const string CompOffApprover = "attendance.compoff.approver";

            public const string CalendarViewSelf = "attendance.calendar.view.self";
            public const string CalendarRosterViewSelf = "attendance.calendar-roster.view.self";
            public const string WorkScheduleViewSelf = "attendance.work-schedule.view.self";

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
          
        public static class Payroll
        {
            public const string PayrollRun = "payroll.run";
            public const string PayslipViewSelf = "payslip.view.self";
            public const string PayslipView = "payslip.view";
        }

        /// <summary>
        /// Permission keys related to offboarding management actions and visibility.
        /// </summary>
        public static class OffboardingManagement
        {
            /// <summary>
            /// Grants access to view the requesting user's own offboarding records and related details
            /// (used by endpoints that return an employee's offboarding, clearances, approvals and timelines).
            /// </summary>
            public const string OffboardingViewSelf = "offboarding.view.self";

            /// <summary>
            /// Grants access to view offboarding records for employees in the requesting user's reporting team
            /// (used by manager/team views such as "my team" offboarding lists and approvals).
            /// </summary>
            public const string OffboardingViewTeam = "offboarding.view.team";

            /// <summary>
            /// Grants access to view offboarding records across the company (global visibility).
            /// </summary>
            public const string OffboardingViewCompany = "offboarding.view.company";

            /// <summary>
            /// Grants access for approvers/managers to perform approval actions (approve/reject) on offboarding requests
            /// and to access approval-related endpoints (used by approval controllers).
            /// Note: This permission is being deprecated. Use OffboardingActionApproverManager or OffboardingActionApproverHR instead.
            /// </summary>
            [Obsolete("Use OffboardingActionApproverManager or OffboardingActionApproverHR instead")]
            public const string OffboardingActionApprover = "offboarding.action.approver";

            /// <summary>
            /// Grants access for reporting managers to perform approval actions (approve/reject) on offboarding requests
            /// for employees reporting to them. Manager approvals require matching the specific reporting manager ID.
            /// </summary>
            public const string OffboardingActionApproverManager = "offboarding.action.approver.manager";

            /// <summary>
            /// Grants access for HR team members to perform approval actions (approve/reject) on offboarding requests
            /// across the company. Any HR user with this permission can approve offboarding requests.
            /// </summary>
            public const string OffboardingActionApproverHR = "offboarding.action.approver.hr";

            /// <summary>
            /// Grants access for employees to perform self-service offboarding actions such as initiating a resignation
            /// and submitting exit interview responses (used by self-service endpoints).
            /// </summary>
            public const string OffboardingActionSelf = "offboarding.action.self";

            /// <summary>
            /// Grants access to revoke offboarding/resignation requests on behalf of employees (HR/manager flows) or to allow
            /// users to revoke their own requests when applicable.
            /// </summary>
            public const string OffboardingRevoke = "offboarding.revoke";

            /// <summary>
            /// Grants access to initiate termination offboarding flows (HR/Admin only operations that create termination records).
            /// </summary>
            public const string OffboardingTerminate = "offboarding.terminate";

            /// <summary>
            /// Grants access to view offboarding history and paginated historical listings.
            /// </summary>
            public const string OffboardingHistoryView = "offboarding.history.view";

            /// <summary>
            /// Grants access to generate and send relieving/offboarding letters to employees (system-generated letters).
            /// </summary>
            public const string OffboardingSendLetter = "offboarding.send.letter";

            /// <summary>
            /// Grants access to upload custom relieving/offboarding letters which can then be sent to employees.
            /// </summary>
            public const string OffboardingUploadLetter = "offboarding.upload.letter";

            /// <summary>
            /// Grants administrative access to modify offboarding records (update core offboarding fields such as LWD,
            /// reason, state) and perform other privileged offboarding operations.
            /// </summary>
            public const string OffboardingManage = "offboarding.manage";

            /// <summary>
            /// Grants access to manage and respond to offboarding checklist items and to perform checklist-related actions
            /// including saving single or bulk checklist responses and initiating clearances.
            /// </summary>
            public const string ManageOffboardingChecklists = "offboarding.checklists.manage";

            /// <summary>
            /// Grants access to create/update/delete notice period configuration entries used during offboarding calculations.
            /// </summary>
            public const string ManageNoticePeriod = "offboarding.noticeperiod.manage";

            /// <summary>
            /// Grants access to manage offboard exit type master data (CRUD operations for exit types).
            /// </summary>
            public const string ManageExitType = "offboarding.exittype.manage";

            /// <summary>
            /// Grants access to manage offboard exit reason master data (CRUD operations for exit reasons).
            /// </summary>
            public const string ManageExitReason = "offboarding.exitreason.manage";

            /// <summary>
            /// Grants access to view collected exit interview responses for offboarding records (used by HR/managers when
            /// reviewing exit interviews and generating relieving letters).
            /// </summary>
            public const string ViewExitInterviewResponses = "offboarding.exitinterviewresponses.view";
        }

        public static class ProbationManagement
        {
            /// <summary>Create probation records (HR/Admin)</summary>
            public const string ProbationCreate = "probation.create";

            /// <summary>HR first-level approval</summary>
            public const string ProbationHrAction = "probation.hr.action";

            /// <summary>Manager final decision</summary>
            public const string ProbationManagerAction = "probation.manager.action";

            /// <summary>View probation for company (HR/Admin)</summary>
            public const string ProbationViewCompany = "probation.view.company";

            /// <summary>View probation for reporting team (Manager)</summary>
            public const string ProbationViewTeam = "probation.view.team";
        }



    }
}
