using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.AspNetCore.Http;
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

        public LeaveTransactionService(ILeaveTransactionRepository repository, IUserManagementService userManagementService, HRMSDbContext context, IFileUploadService fileUploadService, IConfiguration configuration)
        {
            _repository = repository;
            _context = context;
            _userManagementService = userManagementService;
            _fileUploadService = fileUploadService;
            _leaveDocumentBasePath = configuration["LeaveManagement:DocumentBasePath"] ?? "";
            _leaveDocumentContainerName = configuration["LeaveManagement:DocumentContainerName"] ?? "";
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

            if(leaveHistoryQuery.CompanyId.HasValue)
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

            // Search EmployeeName, LeaveReason, LeaveDetail
            if (!string.IsNullOrWhiteSpace(leaveHistoryQuery.SearchTerm))
            {
                var searchTerm = leaveHistoryQuery.SearchTerm.Trim();
                query = query.Where(t =>
                    (!string.IsNullOrEmpty(t.EmployeeName) && t.EmployeeName.Contains(searchTerm, StringComparison.CurrentCultureIgnoreCase)) ||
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
            return await _repository.GetLeaveTransactionByIdAsync(id);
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

        public Task<string> UploadLeaveDocumentAsync(IFormFile leaveDocument, long empId)
        {
            using var memoryStream = new MemoryStream();
            leaveDocument.CopyTo(memoryStream);
            var fileBytes = memoryStream.ToArray();
            var base64String = Convert.ToBase64String(fileBytes);
            var leaveDocumentBase64 = $"data:{leaveDocument.ContentType};base64,{base64String}";


            // Use the file upload service to upload the document
            return _fileUploadService.UploadBase64File(leaveDocumentBase64, $"{_leaveDocumentBasePath}/leave_documents","");
        }
    }
}
