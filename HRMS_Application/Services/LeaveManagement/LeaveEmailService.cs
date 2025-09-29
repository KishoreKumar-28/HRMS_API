using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.Email;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveEmailService : ILeaveEmailService
    {
        private readonly IEmailSender _emailSender;
        public LeaveEmailService(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public async Task<bool> SendLeaveResponse(LeaveTransactionDto leaveTransactionDto)
        {
            var subject = "Leave Application Response";
            var toEmail = ""; // Fetch employee email based on leaveTransactionDto.EmpId
            var toEmployeeName = ""; // Fetch employee name based on leaveTransactionDto.EmpId
            var leaveType = ""; // Fetch leave type based on leaveTransactionDto.LeaveTypeId
            var leaveStatus = leaveTransactionDto.LeaveStatus == 1 ? "Approved" : "Rejected";
            var leaveDays = ""; // Format leave days based on leaveTransactionDto.NumberOfDays

            // Build Email body
            var bodyHtml = EmailTemplates.BuildLeaveApprovedEmail(toEmployeeName, leaveType, leaveDays);

            // Send email notification
            await _emailSender.SendEmailAsync(toEmail, subject, bodyHtml);

            return true;
        }

        public async Task<bool> SendForApproval(LeaveTransactionDto leaveTransactionDto)
        {
            var subject = "Leave Approval Request";
            var toEmail = ""; // Fetch employee email based on leaveTransactionDto.EmpId
            var managerName = ""; // Fetch manager name based on leaveTransactionDto.ManagerId
            var EmployeeName = ""; // Fetch employee name based on leaveTransactionDto.EmpId
            var leaveType = ""; // Fetch leave type based on leaveTransactionDto.LeaveTypeId
            var leaveDays = ""; // Format leave days based on leaveTransactionDto.NumberOfDays
            var approvalUrl = ""; // Generate approval URL based on your application's routing

            // Build Email body
            var bodyHtml = EmailTemplates.BuildLeaveApprovalRequestEmail(managerName, EmployeeName, leaveType, leaveDays, approvalUrl);

            // Send email notification
            await _emailSender.SendEmailAsync(toEmail, subject, bodyHtml);

            return true;
        }
    }
}
