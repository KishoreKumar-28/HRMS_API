using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.WFHManagement;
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
            return await _repository.GetWfhTransactionByIdAsync(id);
        }

        public async Task<PagedResult<WfhTransactionDto>> GetWFHTransactionsAsync(WfhHistoryQuery wfhHistoryQuery)
        {
            var query = await _repository.QueryWfhTransactions();

            if (wfhHistoryQuery.EmpId.HasValue)
                query = query.Where(x => x.EmpId == wfhHistoryQuery.EmpId.Value);

            if (wfhHistoryQuery.Status.HasValue)
                query = query.Where(x => x.Status == wfhHistoryQuery.Status.Value);

            var totalCount = query.Count();
            var items = query
                .Skip((wfhHistoryQuery.PageNumber - 1) * wfhHistoryQuery.PageSize)
                .Take(wfhHistoryQuery.PageSize)
                .ToList();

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
            var filePath = await _fileUploadService.UploadBase64FileAsync(
                wfhDocument,
                fileName,
                user.CompanyName ?? "DefaultCompany",
                user.BranchName ?? "DefaultBranch",
                user.EmployeeCode ?? empId.ToString(),
                _wfhDocumentContainerName
            );
            return filePath;
        }
    }
}
