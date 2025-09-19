namespace HRMS_Domain.Models.Result
{
    public class LeaveValidationResult
    {
        public bool CanApply { get; set; }
        public string? FailureReason { get; set; }

        public static LeaveValidationResult Success()
            => new()
            { CanApply = true };

        public static LeaveValidationResult Fail(string reason)
            => new()
            { CanApply = false, FailureReason = reason };
    }
}
