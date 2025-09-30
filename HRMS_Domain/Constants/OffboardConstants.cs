namespace HRMS_Domain.Constants
{
    public static class OffboardConstants
    {
        // State for Offboarding process
        public const string StateInitiated = "Initiated";
        public const string StateWithdrawn = "Withdrawn";
        public const string StateUnderApproval = "UnderApproval";
        public const string StateApproved = "Approved";
        public const string StateInProgress = "InProgress";
        public const string StateExitInterviewDone = "ExitInterviewDone";
        public const string StateCompleted = "Completed";
        public const string StateRejected = "Rejected";

        // Roles for Approval process
        public const string RoleManager = "Manager";
        public const string RoleHR = "HR";

        // Decisions for Approval process
        public const string DecisionPending = "Pending";
        public const string DecisionApproved = "Approved";
        public const string DecisionRejected = "Rejected";
    }
}
