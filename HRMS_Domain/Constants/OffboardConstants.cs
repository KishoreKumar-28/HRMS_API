namespace HRMS_Domain.Constants
{
    public static class OffboardConstants
    {
        // State for Offboarding process
        public const string StateInitiated = "Initiated";
        public const string StateRevoked = "Revoked";
        public const string StateApprovalInProgress = "ApprovalInProgress";
        public const string StateApproved = "Approved";
        public const string StateClearancePending = "ClearancePending";
        public const string StateClearanceDone = "ClearanceDone";
        public const string StateExitInterviewPending = "ExitInterviewPending";
        public const string StateExitInterviewDone = "ExitInterviewDone";
        public const string StateCompleted = "Completed";
        public const string StateRejected = "Rejected";
        public const string StateTerminated = "Terminated";

        // Roles for Approval process
        public const string RoleManager = "Manager";
        public const string RoleHR = "HR";

        // Decisions for Approval process
        public const string DecisionPending = "Pending";
        public const string DecisionApproved = "Approved";
        public const string DecisionRejected = "Rejected";

        // Approval Levels and Total Approval Levels
        public const int TotalApprovalLevels = 2;
        public const int ApprovalLevel1 = 1;
        public const int ApprovalLevel2 = 2;

        // Clearance Status
        public const string ClearanceStatusOpen = "Open";
        public const string ClearanceStatusCompleted = "Completed";

        // ApprovalTypes
        public const string ApprovalTypeOffboard = "Offboard";
        public const string ApprovalTypeRevoke = "Revoke";

        // ExitTypeIds
        public const int ExitTypeIdResignation = 1;
        public const int ExitTypeIdTermination = 2;
    }
}
