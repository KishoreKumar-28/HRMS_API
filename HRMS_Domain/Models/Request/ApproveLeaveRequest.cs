namespace HRMS_Domain.Models.Request
{
    public class ApproveLeaveRequest
    {
        public long LeaveTransactionId { get; set; }
        
        public int EmpId { get; set; }
        
        public int LeaveTypeId { get; set; }

        public bool IsApproved { get; set; }

        public int ApprovedBy { get; set; }
    }
}
