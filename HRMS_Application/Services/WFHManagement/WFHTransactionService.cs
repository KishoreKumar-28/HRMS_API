using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.WFHManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HRMS_Application.Services.WFHManagement
{
    /// <inheritdoc />
    public class WfhTransactionService : IWfhTransactionService
    {
        private readonly IWfhTransactionRepository _repository;
        private readonly HRMSDbContext _context;
        private readonly IUserManagementService _userManagementService;
        private readonly IFileUploadService _fileUploadService;
        private readonly string _wfhDocumentBasePath;
        private readonly string _wfhDocumentContainerName;

        public WfhTransactionService(
            IWfhTransactionRepository repository,
            IUserManagementService userManagementService,
            HRMSDbContext context,
            IFileUploadService fileUploadService,
            IConfiguration configuration)
        {
            _repository = repository;
            _context = context;
            _userManagementService = userManagementService;
            _fileUploadService = fileUploadService;
            _wfhDocumentBasePath = configuration["WFHManagement:DocumentBasePath"] ?? "";
            _wfhDocumentContainerName = configuration["WFHManagement:DocumentContainerName"] ?? "";
        }

        public async Task<WfhTransactionDto> CreateWFHTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            ArgumentNullException.ThrowIfNull(wfhTransactionDto);

            var created = await _repository.CreateWfhTransactionAsync(wfhTransactionDto);
            return created;
        }

        public async Task<bool> DeleteWFHTransactionAsync(long wfhTransactionId, int deletedBy)
        {
            return await _repository.DeleteWfhTransactionAsync(wfhTransactionId, deletedBy);
        }

        public async Task<WfhTransactionDto> GetWFHTransactionByIdAsync(long id)
        {
            var wfhTransaction =  await _repository.GetWfhTransactionByIdAsync(id);

            wfhTransaction.IsRead = true;
            await _repository.UpdateWfhTransactionAsync(wfhTransaction);

            return wfhTransaction;
        }

        public async Task<PagedResult<WfhTransactionDto>> GetWFHTransactionsAsync(WfhHistoryQuery wfhHistoryQuery)
        {
            var query = await _repository.QueryWfhTransactions();

            if (wfhHistoryQuery.CompanyId.HasValue)
            {
                // Get empIds for the company
                var empList = await _userManagementService.GetUserListAsync(wfhHistoryQuery.CompanyId.Value);

                query = query.Where(t => empList.Select(e => e.UserId).Contains(t.EmpId));
            }

            // Filter by employee
            if (wfhHistoryQuery.EmpId.HasValue && wfhHistoryQuery.EmpId.Value > 0)
                query = query.Where(t => t.EmpId == wfhHistoryQuery.EmpId.Value);

            // Filter by reporting manager
            if (wfhHistoryQuery.ReportingManagerId.HasValue)
            {
                var employeeList = await _userManagementService.GetUserListAsync(
                                       reportingToId: wfhHistoryQuery.ReportingManagerId.Value
                                   ) ?? [];

                var employeeIdList = employeeList.Select(e => e.UserId).ToList();

                if (employeeIdList.Count > 0)
                    query = query.Where(t => employeeIdList.Contains(t.EmpId));
            }

            // Filter by status
            if (wfhHistoryQuery.Status.HasValue)
                query = query.Where(t => t.Status == wfhHistoryQuery.Status.Value);

            // Filter by date range
            if (wfhHistoryQuery.FromDate.HasValue)
                query = query.Where(t => t.FromDate >= wfhHistoryQuery.FromDate.Value);
            if (wfhHistoryQuery.ToDate.HasValue)
                query = query.Where(t => t.ToDate <= wfhHistoryQuery.ToDate.Value);

            // Sorting
            if (!string.IsNullOrWhiteSpace(wfhHistoryQuery.SortBy))
            {
                query = wfhHistoryQuery.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(e => EF.Property<object>(e, wfhHistoryQuery.SortBy))
                    : query.OrderBy(e => EF.Property<object>(e, wfhHistoryQuery.SortBy));
            }
            else
            {
                query = query.OrderByDescending(t => t.CreatedAt);
            }

            // Search EmployeeName, EmployeeCode
            if (!string.IsNullOrWhiteSpace(wfhHistoryQuery.SearchTerm))
            {
                var searchTerm = wfhHistoryQuery.SearchTerm.Trim();
                query = query.Where(t =>
                    (!string.IsNullOrEmpty(t.EmployeeName) && t.EmployeeName.Contains(searchTerm, StringComparison.CurrentCultureIgnoreCase)) ||
                    (!string.IsNullOrEmpty(t.EmployeeCode) && t.EmployeeCode.Contains(searchTerm, StringComparison.CurrentCultureIgnoreCase))
                );
            }

            // Count before paging
            var totalCount = await query.CountAsync();

            if (wfhHistoryQuery.PageSize > 0)
            {
                query = query
                    .Skip((wfhHistoryQuery.PageNumber - 1) * wfhHistoryQuery.PageSize)
                    .Take(wfhHistoryQuery.PageSize);
            }

            var items = await query.ToListAsync();

            return new PagedResult<WfhTransactionDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = wfhHistoryQuery.PageNumber,
                PageSize = wfhHistoryQuery.PageSize
            };
        }

        public async Task<IEnumerable<WfhTransactionDto>> GetWFHTransactionsByEmployeeIdAsync(long empId)
        {
            var query = await _repository.QueryWfhTransactions();
            return query.Where(x => x.EmpId == empId).ToList();
        }

        public async Task<WfhTransactionDto> UpdateWFHTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            ArgumentNullException.ThrowIfNull(wfhTransactionDto);

            var updated = await _repository.UpdateWfhTransactionAsync(wfhTransactionDto);
            return updated;
        }

        public async Task<string> UploadWFHDocumentAsync(string wfhDocument, long empId)
        {
            if (string.IsNullOrWhiteSpace(wfhDocument))
                throw new ArgumentException("Document is required", nameof(wfhDocument));

            var user = (await _userManagementService.GetUserListAsync(userId: (int)empId)).FirstOrDefault();
            if (user == null)
                throw new InvalidOperationException("Employee not found");

            var fileName = $"WFH_{empId}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
            var filePath = await _fileUploadService.UploadBase64File(
                wfhDocument,
                fileName,
                user.CompanyName ?? "DefaultCompany",
                user.BranchName ?? "DefaultBranch",
                user.EmployeeCode ?? empId.ToString(),
                _wfhDocumentContainerName
            );
            return filePath.FileUrl;
        }
    }
}
