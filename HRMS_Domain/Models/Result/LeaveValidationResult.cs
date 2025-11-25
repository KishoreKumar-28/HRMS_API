namespace HRMS_Domain.Models.Result
{
    public class LeaveValidationResult
    {
        public bool CanApply { get; set; }
        public bool Success { get; set; }
        public string? FailureReason { get; set; }
        public object? Data { get; set; }

        public static LeaveValidationResult Valid()
            => new()
            { CanApply = true, Success = true};

        public static LeaveValidationResult Invalid(string reason)
            => new()
            { CanApply = false, Success = false, FailureReason = reason };
    }
}
