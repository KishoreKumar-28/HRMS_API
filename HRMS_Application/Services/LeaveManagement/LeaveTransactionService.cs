using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <inheritdoc />
    public class LeaveTransactionService : ILeaveTransactionService
    {
        private readonly ILeaveTransactionRepository _repository;
        private readonly HRMSDbContext _context;
        private readonly IUserManagementService _userManagementService;
        private readonly IFileUploadService _fileUploadService;
        private readonly string _leaveDocumentBasePath;
        private readonly string _leaveDocumentContainerName;
        private readonly CurrentUserAccessor _user;

        public LeaveTransactionService(ILeaveTransactionRepository repository, IUserManagementService userManagementService, HRMSDbContext context, IFileUploadService fileUploadService, IConfiguration configuration, CurrentUserAccessor user)
        {
            _repository = repository;
            _context = context;
            _userManagementService = userManagementService;
            _fileUploadService = fileUploadService;
            _leaveDocumentBasePath = configuration["LeaveManagement:DocumentBasePath"] ?? "";
            _leaveDocumentContainerName = configuration["LeaveManagement:DocumentContainerName"] ?? "";
            _user = user;
        }

        public async Task<LeaveTransactionDto> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            var createdEntity = await _repository.CreateLeaveTransactionAsync(leaveTransactionDto);
            return createdEntity;
        }

        public async Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy)
        {
            return await _repository.DeleteLeaveTransactionAsync(leaveTransactionId, deletedBy);
        }

        public async Task<PagedResult<LeaveTransactionDto>> GetLeaveTransactionsAsync(LeaveHistoryQuery leaveHistoryQuery)
        {
            var query = await _repository.QueryLeaveTransactions();

            if (leaveHistoryQuery.CompanyId.HasValue)
            {
                // Get empIds for the company
                var empList = await _userManagementService.GetUserListAsync(leaveHistoryQuery.CompanyId.Value);

                query = query.Where(t => empList.Select(e => e.UserId).Contains(t.EmpId));
            }

            // Filter by employee
            if (leaveHistoryQuery.EmpId.HasValue && leaveHistoryQuery.EmpId.Value > 0)
                query = query.Where(t => t.EmpId == leaveHistoryQuery.EmpId.Value);

            // Filter by reporting manager
            if (leaveHistoryQuery.ReportingManagerId.HasValue)
            {
                var employeeList = await _userManagementService.GetUserListAsync(
                                       reportingToId: leaveHistoryQuery.ReportingManagerId.Value
                                   ) ?? new List<UserDto>();

                var employeeIdList = employeeList.Select(e => e.UserId).ToList();

                if (employeeIdList.Count > 0)
                    query = query.Where(t => employeeIdList.Contains(t.EmpId));
            }

            // Filter by status
            if (leaveHistoryQuery.Status.HasValue)
                query = query.Where(t => t.LeaveStatus == leaveHistoryQuery.Status.Value);

            // Filter by date range
            if (leaveHistoryQuery.FromDate.HasValue)
                query = query.Where(t => t.FromDate >= leaveHistoryQuery.FromDate.Value);
            if (leaveHistoryQuery.ToDate.HasValue)
                query = query.Where(t => t.ToDate <= leaveHistoryQuery.ToDate.Value);

            // Sorting
            if (!string.IsNullOrWhiteSpace(leaveHistoryQuery.SortBy))
            {
                query = leaveHistoryQuery.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(e => EF.Property<object>(e, leaveHistoryQuery.SortBy))
                    : query.OrderBy(e => EF.Property<object>(e, leaveHistoryQuery.SortBy));
            }
            else
            {
                query = query.OrderByDescending(t => t.CreatedAt);
            }

            // Search EmployeeName, EmployeeCode , LeaveReason, LeaveDetail
            if (!string.IsNullOrWhiteSpace(leaveHistoryQuery.SearchTerm))
            {
                var searchTerm = leaveHistoryQuery.SearchTerm.Trim();
                query = query.Where(t =>
                    (!string.IsNullOrEmpty(t.EmployeeName) && t.EmployeeName.Contains(searchTerm, StringComparison.CurrentCultureIgnoreCase)) ||
                    (!string.IsNullOrEmpty(t.EmpCode) && t.EmpCode.Contains(searchTerm, StringComparison.CurrentCultureIgnoreCase)) ||
                    (!string.IsNullOrEmpty(t.LeaveReason) && t.LeaveReason.Contains(searchTerm, StringComparison.CurrentCultureIgnoreCase)) ||
                    (!string.IsNullOrEmpty(t.Remarks) && t.Remarks.Contains(searchTerm, StringComparison.CurrentCultureIgnoreCase))
                );
            }

            // Count before paging
            var totalCount = await query.CountAsync();

            if (leaveHistoryQuery.PageSize > 0)
            {
                query = query
                    .Skip((leaveHistoryQuery.PageNumber - 1) * leaveHistoryQuery.PageSize)
                    .Take(leaveHistoryQuery.PageSize);
            }

            var items = await query.ToListAsync();

            return new PagedResult<LeaveTransactionDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = leaveHistoryQuery.PageNumber,
                PageSize = leaveHistoryQuery.PageSize
            };
        }

        public async Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id)
        {
            // Get Current Logged in User ID
            int loggedInUserId = _user.UserIdInt();
            bool isSuperAdmin = _user.IsSuperAdmin();
            Guid loggedInUserCompanyId = _user.CompanyId();
            int loggedInUserBranchId = _user.BranchId();

            var leaveTransaction = await _repository.GetLeaveTransactionByIdAsync(id);

            // Authorization Check
            if (!isSuperAdmin)
            {
                var empDetails = await _userManagementService.GetUserByIdAsync(leaveTransaction.EmpId, new());
                if (empDetails == null || leaveTransaction.EmpId != loggedInUserId ||
                    empDetails.CompanyId != loggedInUserCompanyId ||
                    (loggedInUserBranchId > 0 && empDetails.BranchId != loggedInUserBranchId))
                {
                    leaveTransaction = new();
                }
            }

            return leaveTransaction;
        }

        public async Task<LeaveTransactionDto> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            var updatedEntity = await _repository.UpdateLeaveTransactionAsync(leaveTransactionDto);
            return updatedEntity;
        }

        public async Task<IEnumerable<LeaveTransactionDto>> GetLeaveTransactionsByEmployeeIdAsync(long empId)
        {
            var leaveTransactions = await _repository.GetLeaveTransactionsByEmployeeIdAsync(empId);
            return leaveTransactions.OrderByDescending(x => x.CreatedAt);
        }

        public async Task<string> UploadLeaveDocumentAsync(string leaveDocument, long empId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(leaveDocument))
                    throw new ArgumentException("Leave document is required.");

                var parts = leaveDocument.Split(',');
                if (parts.Length < 2)
                    throw new ArgumentException("Invalid leave document format.");

                var base64String = parts[1];

                byte[] fileBytes;
                try
                {
                    fileBytes = Convert.FromBase64String(base64String);
                }
                catch (FormatException)
                {
                    throw new ArgumentException("The provided string is not a valid Base64 encoded string.");
                }

                // Validate file size (max 2 MB)
                if (fileBytes.Length > 2 * 1024 * 1024)
                    throw new ArgumentException("The file size exceeds the maximum limit of 2 MB.");

                // Validate file type (PDF, JPG, JPEG, PNG)
                var headerBytes = fileBytes.Take(8).ToArray();
                bool isPdf = headerBytes.Take(4).SequenceEqual("%PDF"u8.ToArray());
                bool isJpg = headerBytes.Take(3).SequenceEqual(new byte[] { 0xFF, 0xD8, 0xFF });
                bool isPng = headerBytes.Take(8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });

                if (!(isPdf || isJpg || isPng))
                    throw new ArgumentException("The file type is not supported. Only PDF, JPG, JPEG, and PNG are allowed.");

                return await _fileUploadService.UploadBase64File(base64String, _leaveDocumentBasePath, _leaveDocumentContainerName);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while uploading the leave document: " + ex.Message);
            }
        }
    }
}
