using HRMS_Domain.Models.Entity;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Configuration
{
    /// <summary>
    /// Strongly typed configuration for permissions.
    /// </summary>
    public class PermissionSettings
    {
        public NotificationConfiguration NotificationConfiguration { get; set; } = new();
        public GoalsReviewsConfiguration GoalsReviewsConfiguration { get; set; } = new();
        public AttendancePermissions Attendance { get; set; } = new();
        public AttendanceReport AttendanceReport { get; set; } = new();
        public UserManagementPermissions UserManagement { get; set; } = new();
        public EventTemplatePermissions EventTemplate { get; set; } = new();
        public GlobalMasterPermissions GlobalMasters { get; set; } = new();
        public LeavePermissions LeaveManagement { get; set; } = new();
        public MRFPermissions MRFPermissions { get; set; } = new();
        public HRAllocations HRAllocations { get; set; } = new();
        public Reimbursement Reimbursement { get; set; } = new();

        public Holidays Holidays { get; set; } = new();
        public CandidateScreenings CandidateScreenings { get; set; } = new();
        public PermissionsManagement PermissionsManagement { get; set; } = new();
        public OnboardingPermissions Onboarding { get; set; } = new();

        public WFHPermissions WFHManagement { get; set; } = new();
        public EmailConfigurationPermission EmailConfiguration { get; set; } = new();

        public DashboardPermissions DashboardPermissions { get; set; } = new DashboardPermissions();

        public ShiftPermissions ShiftPermissions { get; set; } = new ShiftPermissions();
        public TemplatePermissions Template { get; set; } = new();

        public CostCenter CostCenter { get; set; } = new();

        public OffboardingPermissions Offboarding { get; set; } = new();
        public Company Company { get; set; } = new();

    }
    public class AttendanceReport
    {
        public string ListViewAll { get; set; } = string.Empty;
        public string ListViewTeam { get; set; } = string.Empty;
        public string ListViewOwn { get; set; } = string.Empty;
        public string SummaryViewAll { get; set; } = string.Empty;
        public string SummaryViewTeam { get; set; } = string.Empty;
        public string SummaryViewOwn { get; set; } = string.Empty;
        public string LateViewAll { get; set; } = string.Empty;
        public string LateViewTeam { get; set; } = string.Empty;

    }
    public class AttendancePermissions
    {
        public string ViewMasters { get; set; } = string.Empty;
        public string ManageMasters { get; set; } = string.Empty;
        public string PunchesUse { get; set; } = string.Empty;
        public string PunchesView { get; set; } = string.Empty;
        public string ViewPolicies { get; set; } = string.Empty;
        public string ManagePolicies { get; set; } = string.Empty;
        public string RegularizationView { get; set; } = string.Empty;
        public string RegularizationViewTeam { get; set; } = string.Empty;
        public string RegularizationViewOwn { get; set; } = string.Empty;
        public string RegularizationApply { get; set; } = string.Empty;
        public string RegularizationReview { get; set; } = string.Empty;
        public string RegularizationReviewTeam { get; set; } = string.Empty;
        public string EmployeePolicyView { get; set; } = string.Empty;
        public string EmployeePolicyManage { get; set; } = string.Empty;
        public string GlobalManageMasters { get; set; } = string.Empty;
        public string ManualScheduler { get; set; } = string.Empty;

    }
    public class GlobalMasterPermissions
    {
        public string GlobalManageMasters { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier or configuration value for managing leave type masters.
        /// </summary>
        public string ManageLeaveTypesMasters { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier or configuration value for managing employee grade masters.
        /// </summary>
        public string ManageEmployeeGradeMasters { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier or configuration value for managing employee type masters.
        /// </summary>
        public string ManageEmployeeTypesMasters { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier or configuration value for managing employee band masters.
        /// </summary>
        public string ManageEmployeeBandMasters { get; set; } = string.Empty;

    }
    public class MRFPermissions
    {
        public string MRFViewHR { get; set; } = string.Empty;
        public string MRFManage { get; set; } = string.Empty;
        public string MRFView { get; set; } = string.Empty;
        public string MRFApprove { get; set; } = string.Empty;

    }
    public class HRAllocations
    {
        public string AllocationManage { get; set; } = string.Empty;
        public string AllocationView { get; set; } = string.Empty;
        public string AllocationHrView { get; set; } = string.Empty;

    }
    public class Holidays
    {
        public string HolidayManage { get; set; } = string.Empty;

        public string HolidayHrManage { get; set; } = string.Empty;

    }

    public class CostCenter
    {
        public string CostCenterManage { get; set; } = string.Empty;
        public string CostCenterFinance {  get; set; } = string.Empty;
    }

    public class CandidateScreenings
    {
        public string CandidateHRView { get; set; } = string.Empty;
        public string CandidateHRManage { get; set; } = string.Empty;
        public string CandidateManage { get; set; } = string.Empty;
        public string CandidateView { get; set; } = string.Empty;


    }
    public class UserManagementPermissions
    {

        public string ManageHr { get; set; } = string.Empty;
        public string ViewOwn { get; set; } = string.Empty;        
    }

    public class EventTemplatePermissions
    {
        public string ManageAdmin { get; set; } = string.Empty;
        public string ManageHr { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents permissions related to leave management.
    /// </summary>
    public class LeavePermissions
    {
        /// <summary>
        /// Permission to manage leave allocations.
        /// </summary>
        public string ManageLeaveEntitlement { get; set; } = string.Empty;

        /// <summary>
        /// Permission for approvers to take action on leave requests.
        /// </summary>
        public string LeaveActionApprover { get; set; } = string.Empty;

        /// <summary>
        /// Permission for users to take action on their own leave requests.
        /// </summary>
        public string LeaveActionSelf { get; set; } = string.Empty;

        /// <summary>
        /// Permission to view own leave records.
        /// </summary>
        public string LeaveViewSelf { get; set; } = string.Empty;

        /// <summary>
        /// Permission to view leave records of the team.
        /// </summary>
        public string LeaveViewTeam { get; set; } = string.Empty;

        /// <summary>
        /// Permission to view leave records of the entire company.
        /// </summary>
        public string LeaveViewCompany { get; set; } = string.Empty;

        /// <summary>
        /// Permission to manage leave policies for the entire company.
        /// </summary>
        public string ManageLeavePolicies { get; set; } = string.Empty;

        public string LeaveEntitlementViewSelf { get; set; } = string.Empty;
    }

    public class Reimbursement
    {
        public string ApproveAsHR { get; set; } = string.Empty;
        public string ApproveAsManager { get; set; } = string.Empty;
        public string ApproveAsFinance { get; set; } = string.Empty;
    }
    public class PermissionsManagement
    {
        public string ManagePermissions { get; set; } = string.Empty;
    }

    public class OnboardingPermissions
    {
        public string DocumentsManage { get; set; } = string.Empty;
        public string DocumentsView { get; set; } = string.Empty;
        public string DocumentsOwn { get; set; } = string.Empty;

    }


    /// <summary>
    /// Represents permissions related to work-from-home (WFH) management.
    /// </summary>
    public class WFHPermissions
    {
        /// <summary>
        /// Permission to manage WFH applications for all users.
        /// </summary>
        public string ManageWfhApplication { get; set; } = string.Empty;

        /// <summary>
        /// Permission for approvers to take action on WFH requests submitted by others.
        /// </summary>
        public string WfhActionApprover { get; set; } = string.Empty;

        /// <summary>
        /// Permission for users to take action on their own WFH requests.
        /// </summary>
        public string WfhActionSelf { get; set; } = string.Empty;

        /// <summary>
        /// Permission to view own WFH records.
        /// </summary>
        public string WfhViewSelf { get; set; } = string.Empty;

        /// <summary>
        /// Permission to view WFH records of the user's team.
        /// </summary>
        public string WfhViewTeam { get; set; } = string.Empty;

        /// <summary>
        /// Permission to view WFH records of the entire company.
        /// </summary>
        public string WfhViewCompany { get; set; } = string.Empty;

        /// <summary>
        /// Permission to manage WFH policies for the entire company.
        /// </summary>
        public string ManageWfhPolicies { get; set; } = string.Empty;

        /// <summary>
        /// Permission to view WFH policies.
        /// </summary>
        public string ViewWfhPolicies { get; set; } = string.Empty;
    }
    public class EmailConfigurationPermission
    {
        public string EmailConfigManage { get; set; } = string.Empty;
    }

    public class NotificationConfiguration
    {
        public string NotificationConfigurationManage { get; set; } = string.Empty;
    }

    public class GoalsReviewsConfiguration
    {
        public string GoalsReviewsManage { get; set; } = string.Empty;
    }

    public class DashboardPermissions
    {
        /// <summary>
        /// Permission to view the HR dashboard.
        /// </summary>
        public string ViewDashboardHR { get; set; } = string.Empty;

        /// <summary>
        /// Permission to view the executive dashboard.
        /// </summary>
        public string ViewDashboardExecutive { get; set; } = string.Empty;
    }

    public class ShiftPermissions
    {
        public string ShiftManagerViewTeam { get; set; } = string.Empty;
    }
    public class TemplatePermissions
    {
        public string ViewTypes { get; set; } = string.Empty;
        public string ManageTypes { get; set; } = string.Empty;

        public string ViewMasters { get; set; } = string.Empty;
        public string ManageMasters { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents permissions related to employee offboarding management.
    /// </summary>
    public class OffboardingPermissions
    {
        /// <summary>
        /// Permission to manage notice period configurations for all employee types.
        /// </summary>
        public string ManageNoticePeriod { get; set; } = string.Empty;

        /// <summary>
        /// Permission to manage offboard exit types master data.
        /// </summary>
        public string ManageExitType { get; set; } = string.Empty;

        /// <summary>
        /// Permission to manage offboard exit reasons master data.
        /// </summary>
        public string ManageExitReason { get; set; } = string.Empty;
    }
    public class Company
    {
        public string ManageConfig { get; set; } = string.Empty;
        public string ViewConfig { get; set; } = string.Empty;
    }
}


