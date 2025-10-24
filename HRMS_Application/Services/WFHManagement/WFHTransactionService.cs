using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Models.Result;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.WFHManagement;
using Microsoft.Extensions.Configuration;

namespace HRMS_Application.Services.WFHManagement
{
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

        public Task<WfhTransactionDto> CreateLeaveTransactionAsync(WfhTransactionDto leaveTransactionDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public Task<WfhTransactionDto> GetLeaveTransactionByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<WfhTransactionDto>> GetLeaveTransactionsAsync(WfhHistoryQuery leaveHistoryQuery)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<WfhTransactionDto>> GetLeaveTransactionsByEmployeeIdAsync(long empId)
        {
            throw new NotImplementedException();
        }

        public Task<WfhTransactionDto> UpdateLeaveTransactionAsync(WfhTransactionDto leaveTransactionDto)
        {
            throw new NotImplementedException();
        }

        public Task<string> UploadLeaveDocumentAsync(string leaveDocument, long empId)
        {
            throw new NotImplementedException();
        }
    }
}
