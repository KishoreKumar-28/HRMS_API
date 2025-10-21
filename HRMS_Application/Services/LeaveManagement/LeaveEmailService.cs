using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.Email;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <inheritdoc />
    public class LeaveEmailService : ILeaveEmailService
    {
        private readonly IEmailSender _emailSender;
        private readonly IUserManagementService _userService;
        private readonly IPersonalDataService _personalDataService;
        private readonly ILeaveTypeService _leaveTypeService;
        private readonly string _leavebaseUrl;

        public LeaveEmailService(
            IEmailSender emailSender,
            IUserManagementService userService,
            ILeaveTypeService leaveTypeService,
            IConfiguration configuration, IPersonalDataService personalDataService)
        {
            _emailSender = emailSender;
            _userService = userService;
            _leaveTypeService = leaveTypeService;
            _leavebaseUrl = configuration["AppSettings:LeaveUrl"] ?? "https://hrms.kryptos.com";
            _personalDataService = personalDataService;
        }

        public async Task<bool> SendLeaveResponse(LeaveTransactionDto leaveTransactionDto)
        {
            if (leaveTransactionDto == null)
                return false;

            // Get employee details
            var employeeDetails = (await _userService.GetUserListAsync(userId: leaveTransactionDto.EmpId)).FirstOrDefault();
            if (employeeDetails == null) return false;

            // Get Personal data details
            var personalDataDetails = await _personalDataService.GetPersonalDataListAsync(leaveTransactionDto.EmpId);
            if (personalDataDetails == null || !personalDataDetails.Any()) return false;
            var empData = personalDataDetails.FirstOrDefault() ?? new();

            // Get leave type details
            var leaveTypeDetails = await _leaveTypeService.GetLeaveTypeAsync(leaveTransactionDto.LeaveTypeId);
            if (leaveTypeDetails == null) return false;

            var subject = $"Leave Application {LeaveStatusConstants.ToDisplayText(leaveTransactionDto.LeaveStatus)}";
            var toEmail = empData.OfficialEmail;
            var toEmployeeName = $"{empData.Name}";
            var leaveType = leaveTypeDetails.LeaveTypeName;

            // Format leave dates
            var leaveDates = FormatLeaveDates(
                leaveTransactionDto.FromDate,
                leaveTransactionDto.FromLeaveDayPart,
                leaveTransactionDto.ToDate,
                leaveTransactionDto.ToLeaveDayPart);

            // Build Email body
            var bodyHtml = EmailTemplates.BuildLeaveApprovedEmail(toEmployeeName, leaveType, leaveDates);

            // Send email notification
            if (string.IsNullOrWhiteSpace(toEmail))
                return false;

            try
            {
                if (!string.IsNullOrWhiteSpace(toEmail))
                {
                    await _emailSender.SendEmailAsync(toEmail, subject, bodyHtml);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> SendForApproval(LeaveTransactionDto leaveTransactionDto)
        {
            if (leaveTransactionDto == null)
                return false;

            // Get employee details
            var employeeDetails = (await _userService.GetUserListAsync(userId: leaveTransactionDto.EmpId)).FirstOrDefault();
            if (employeeDetails == null) return false;

            // Get Employee Personal data details
            var empPersonalDetails = await _personalDataService.GetPersonalDataListAsync(leaveTransactionDto.EmpId);
            if (empPersonalDetails == null || !empPersonalDetails.Any()) return false;
            var empData = empPersonalDetails.FirstOrDefault() ?? new();

            // Get manager details
            var managerDetails = (await _userService.GetUserListAsync(userId: employeeDetails.ReportingTo ?? 0)).FirstOrDefault();
            if (managerDetails == null) return false;

            // Get Manager Personal data details
            var managerPersonalDetails = await _personalDataService.GetPersonalDataListAsync(employeeDetails.ReportingTo ?? 0);
            if (managerPersonalDetails == null || !managerPersonalDetails.Any()) return false;
            var managerData = managerPersonalDetails.FirstOrDefault() ?? new();

            // Get leave type details
            var leaveTypeDetails = await _leaveTypeService.GetLeaveTypeAsync(leaveTransactionDto.LeaveTypeId);
            if (leaveTypeDetails == null) return false;

            var subject = "Leave Approval Request";
            var toEmail = managerData.OfficialEmail;
            var managerName = $"{managerData.Name}";
            var employeeName = $"{empData.Name}";
            var leaveType = leaveTypeDetails.LeaveTypeName;

            // Format leave dates
            var leaveDates = FormatLeaveDates(
                leaveTransactionDto.FromDate,
                leaveTransactionDto.FromLeaveDayPart,
                leaveTransactionDto.ToDate,
                leaveTransactionDto.ToLeaveDayPart);

            // Encode LeaveTransactionId as Base64 to make it URL safe
            var encodedId = Convert.ToBase64String(BitConverter.GetBytes(leaveTransactionDto.LeaveTransactionId));

            // Generate approval URL
            var approvalUrl = $"{_leavebaseUrl}?transactionId={encodedId}";

            // Build Email body
            var bodyHtml = EmailTemplates.BuildLeaveApprovalRequestEmail(managerName, employeeName, leaveType, leaveDates, approvalUrl);

            // Send email notification
            if (string.IsNullOrWhiteSpace(toEmail))
                return false;

            try
            {
                if (!string.IsNullOrWhiteSpace(toEmail))
                {
                    await _emailSender.SendEmailAsync(toEmail, subject, bodyHtml);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string FormatLeaveDates(DateOnly fromDate, int fromLeaveDayPart, DateOnly toDate, int? toLeaveDayPart)
        {
            string GetDayPartText(int dayPart)
            {
                return dayPart switch
                {
                    LeaveDayPartConstants.FirstHalf => "First Half",
                    LeaveDayPartConstants.SecondHalf => "Second Half",
                    LeaveDayPartConstants.FullDay => "Full Day",
                    _ => "Full Day"
                };
            }

            string formatDate = fromDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);

            // For single day leave
            if (fromDate == toDate)
            {
                return $"{formatDate} ({GetDayPartText(fromLeaveDayPart)})";
            }

            // For multiple days
            string fromDayPart = fromLeaveDayPart == LeaveDayPartConstants.FullDay ? "" : $" ({GetDayPartText(fromLeaveDayPart)})";
            string toDayPart = !toLeaveDayPart.HasValue || toLeaveDayPart == LeaveDayPartConstants.FullDay
                ? ""
                : $" ({GetDayPartText(toLeaveDayPart.Value)})";

            string toFormatDate = toDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);

            return $"{formatDate}{fromDayPart} to {toFormatDate}{toDayPart}";
        }
    }
}
