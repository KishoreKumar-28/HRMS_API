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
    public class WFHTransactionService : IWFHTransactionService
    {
        private readonly IWFHTransactionRepository _repository;
        private readonly HRMSDbContext _context;
        private readonly IUserManagementService _userManagementService;
        private readonly IFileUploadService _fileUploadService;
        private readonly string _wfhDocumentBasePath;
        private readonly string _wfhDocumentContainerName;

        public WFHTransactionService(IWFHTransactionRepository repository, IUserManagementService userManagementService, HRMSDbContext context, IFileUploadService fileUploadService, IConfiguration configuration)
        {
            _repository = repository;
            _context = context;
            _userManagementService = userManagementService;
            _fileUploadService = fileUploadService;
            _wfhDocumentBasePath = configuration["WFHManagement:DocumentBasePath"] ?? "";
            _wfhDocumentContainerName = configuration["WFHManagement:DocumentContainerName"] ?? "";
        }

        public Task<WfhTransactionDto> CreateWFHTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteWFHTransactionAsync(long wfhTransactionId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public Task<WfhTransactionDto> GetWFHTransactionByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<WfhTransactionDto>> GetWFHTransactionsAsync(WfhHistoryQuery wfhHistoryQuery)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<WfhTransactionDto>> GetWFHTransactionsByEmployeeIdAsync(long empId)
        {
            throw new NotImplementedException();
        }

        public Task<WfhTransactionDto> UpdateWFHTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            throw new NotImplementedException();
        }

        public Task<string> UploadWFHDocumentAsync(string wfhDocument, long empId)
        {
            throw new NotImplementedException();
        }
    }
}
