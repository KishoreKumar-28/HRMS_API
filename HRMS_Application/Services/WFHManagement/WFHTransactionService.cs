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
        public Task<LeaveValidationResult> ApplyWfh(ApplyWfhRequest applyWfhRequest, int createdBy)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ApproveWfh(long wfhTransactionId, int approvedBy)
        {
            throw new NotImplementedException();
        }

        public Task<LeaveValidationResult> CanApplyWfh(int empId, DateOnly startDate, DateOnly endDate, decimal numberOfDays)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<WfhTransactionDto>> GetWfhHistory(WfhHistoryQuery query)
        {
            throw new NotImplementedException();
        }

        public Task<WfhTransactionDto> GetWfhTransactionByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RejectWfh(long wfhTransactionId, int rejectedBy)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RevokeWfh(long wfhTransactionId, int cancelledBy)
        {
            throw new NotImplementedException();
        }

        public Task<bool> WithdrawWfh(long wfhTransactionId, int withdrawnBy)
        {
            throw new NotImplementedException();
        }
    }
}
