using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Linq;
using System.Security;

namespace HRMS_Application.Services.Reimbursement
{
    public class DataReimbursementService : IDataReimbursementService
    {
        private readonly IDataReimbursementRepository _repository;
        private readonly IEmailSender _emailSender;
        private readonly HRMSDbContext _context;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;


        public DataReimbursementService(IDataReimbursementRepository repository,  IEmailSender emailSender, HRMSDbContext context, CurrentUserAccessor user, IOptions<PermissionSettings> permissionSettings)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _context = context;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        public async Task<int> CreateAsync(DataReimbursementDto dto, int createdBy, Guid companyId, short branchId, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            if (dto.Amount <= 0 || dto.Amount > 600)
                throw new ArgumentException("Amount must be greater than zero and lesser than 600.", nameof(dto.Amount));

            if (string.IsNullOrWhiteSpace(dto.BillNo))
                throw new ArgumentException("Bill number is required.", nameof(dto.BillNo));

            if (string.IsNullOrWhiteSpace(dto.DocumentUrl))
                throw new ArgumentException("Document URL is required.", nameof(dto.DocumentUrl));

            if (string.IsNullOrWhiteSpace(dto.Description))
                throw new ArgumentException("Description is required.", nameof(dto.Description));

            int statusId = await _repository.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);

            var entity = new DataReimbursement
            {
                UserId = createdBy,
                CompanyId =companyId,
                BranchId = branchId,
                Amount = dto.Amount,
                TotalAmount = dto.TotalAmount,
                BillNo = dto.BillNo.Trim(),
                BillDate = dto.BillDate,
                BillPeriod = dto.BillPeriod,
                DocumentUrl = dto.DocumentUrl.Trim(),
                Description = dto.Description.Trim(),
                StatusId = statusId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            var reimbursementId = await _repository.CreateAsync(entity, cancellationToken);

            var creator = await _repository.GetUserByIdAsync(createdBy, cancellationToken);
            if (creator?.ReportingTo != null)
            {
                var reportingUser = await _repository.GetUserByIdAsync(creator.ReportingTo.Value, cancellationToken);
                if (reportingUser != null)
                {
                    string approvalUrl = $"https://yourfrontend.com/reimbursements/approve/{reimbursementId}";
                    string emailBody = EmailTemplates.BuildReimbursementApprovalEmail(
                        reportingUser.UserName,
                        creator.UserName,
                        dto.Amount.ToString("0.00"),
                        dto.Description,
                        approvalUrl
                    );

                    await _emailSender.SendEmailAsync(reportingUser.Email, "Data Reimbursement Approval Request", emailBody, cancellationToken);
                }
            }

            return reimbursementId;
        }

        public async Task<(IEnumerable<DataReimbursementDto> Items, int TotalCount)> GetAllAsync(
     Guid companyId,
     ReimbursementQueryParameters queryParams,
     CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();

            var hasManagerPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsManager, cancellationToken);
            var hasHRPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsHR, cancellationToken);
            var hasFinancePermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsFinance, cancellationToken);

            var statusDeptHeadId = await _repository.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);
            var statusHRId = await _repository.GetStatusIdByNameAsync("Pending HR", cancellationToken);
            var statusFinanceId = await _repository.GetStatusIdByNameAsync("Pending Finance", cancellationToken);
            var statusApprovedId = await _repository.GetStatusIdByNameAsync("Approved", cancellationToken);

            var query = _context.DataReimbursements.Where(x => x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
            {
                var searchTerm = queryParams.SearchTerm.ToLower();
                query = query.Where(x =>
                    (!string.IsNullOrEmpty(x.BillNo) && x.BillNo.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(x.Description) && x.Description.ToLower().Contains(searchTerm)));
            }

            if (hasHRPermission)
            {
                query = query.Where(x => x.StatusId == statusHRId);
            }
            else if (hasFinancePermission)
            {
                query = query.Where(x => x.StatusId == statusFinanceId);
            }
            else
            {
                var reportingUserIds = await _context.Users
                    .Where(u => u.ReportingTo == userId)
                    .Select(u => u.UserId)
                    .ToListAsync(cancellationToken);

                if (reportingUserIds.Any())
                {
                    query = query.Where(x => reportingUserIds.Contains(x.UserId) && x.StatusId == statusDeptHeadId);
                }
                else
                {
                    query = query.Where(x => x.UserId == userId);
                }
            }

            int totalCount = await query.CountAsync(cancellationToken);

            var entities = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .ToListAsync(cancellationToken);

            var allStatusIds = entities
                .Select(e => e.StatusId)
                .Concat(entities.Where(e => e.FinanceStatusId.HasValue).Select(e => e.FinanceStatusId!.Value))
                .Distinct()
                .ToList();

            var statusNameDict = new Dictionary<int, string>();
            foreach (var statusId in allStatusIds)
            {
                try
                {
                    var name = await _repository.GetStatusNameByIdAsync(statusId, cancellationToken);
                    statusNameDict[statusId] = name;
                }
                catch
                {
                    statusNameDict[statusId] = "Unknown";
                }
            }

            var result = entities.Select(x => new DataReimbursementDto
            {
                DataReimbursementId = x.DataReimbursementId,
                Amount = x.Amount,
                TotalAmount = x.TotalAmount,
                BillNo = x.BillNo,
                BillDate = (DateOnly)x.BillDate!,
                BillPeriod = (DateOnly)x.BillPeriod!,
                DocumentUrl = x.DocumentUrl!,
                Description = x.Description!,
                ApprovalStatus = statusNameDict.TryGetValue(x.StatusId, out var status) ? status : "Unknown"
            });

            return (result, totalCount);
        }


        public async Task UpdateAsync(int id, DataReimbursementDto dto, int editedBy, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Reimbursement with id {id} not found.");

            entity.Amount = dto.Amount;
            entity.TotalAmount = dto.TotalAmount;
            entity.BillNo = dto.BillNo;
            entity.BillDate = dto.BillDate;
            entity.BillPeriod = dto.BillPeriod;
            entity.DocumentUrl = dto.DocumentUrl;
            entity.Description = dto.Description;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = editedBy;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<DataReimbursementDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                return null;

            return MapToDto(entity);
        }


        public async Task DeleteAsync(int id, int deletedBy, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Reimbursement with id {id} not found.");

            await _repository.DeleteAsync(id, cancellationToken);
        }

        public async Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Reimbursement with id {id} not found.");

            var creator = await _repository.GetUserByIdAsync(entity.UserId, cancellationToken);
            if (creator == null)
                throw new KeyNotFoundException("Creator not found.");

            var currentStatusName = await _repository.GetStatusNameByIdAsync(entity.StatusId, cancellationToken);

            switch (currentStatusName)
            {
                case "Pending Dept Head":
                    if (approverId != creator.ReportingTo)
                        throw new UnauthorizedAccessException("Only the reporting head can approve this stage.");

                    entity.ReportingHeadApprovedBy = approverId;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Pending HR", cancellationToken);
                    break;

                case "Pending HR":
                    entity.HrmanagerApprovedBy = approverId;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Pending Finance", cancellationToken);
                    break;

                case "Pending Finance":
                    entity.FinanceApprovedBy = approverId;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Closed", cancellationToken);
                    entity.FinanceStatusId = entity.StatusId;
                    break;

                default:
                    throw new InvalidOperationException("Reimbursement cannot be approved in its current status.");
            }

            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Reimbursement with id {id} not found.");

            var creator = await _repository.GetUserByIdAsync(entity.UserId, cancellationToken);
            if (creator == null)
                throw new KeyNotFoundException("Creator not found.");

            var currentStatusName = await _repository.GetStatusNameByIdAsync(entity.StatusId, cancellationToken);

            switch (currentStatusName)
            {
                case "PendingDeptHead":
                    if (approverId != creator.ReportingTo)
                        throw new UnauthorizedAccessException("Only the reporting head can reject this stage.");

                    entity.ReportingHeadApprovedBy = approverId;
                    break;

                case "PendingHR":
                    entity.HrmanagerApprovedBy = approverId;
                    break;

                case "PendingFinance":
                    entity.FinanceApprovedBy = approverId;
                    break;

                default:
                    throw new InvalidOperationException("Reimbursement cannot be rejected in its current status.");
            }

            entity.StatusId = await _repository.GetStatusIdByNameAsync("Rejected", cancellationToken);
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<IEnumerable<DataReimbursementDto>> GetPendingByUserAsync(int userId, CancellationToken cancellationToken = default)
        {
            int statusId = await _repository.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);
            var list = await _repository.GetPendingByStatusAsync(statusId, cancellationToken);
            var userList = list.Where(r => r.UserId == userId);

            return userList.Select(MapToDto);
        }

        private static DataReimbursementDto MapToDto(DataReimbursement entity) =>
            new DataReimbursementDto
            {
                DataReimbursementId = entity.DataReimbursementId,
                Amount = entity.Amount,
                TotalAmount = entity.TotalAmount,
                BillNo = entity.BillNo,
                BillDate = (DateOnly)entity.BillDate!,
                BillPeriod = (DateOnly)entity.BillPeriod!,
                DocumentUrl = entity.DocumentUrl!,
                Description = entity.Description!
            };

        public async Task<int> GetStatusIdByNameAsync(string statusName, CancellationToken cancellationToken = default)
        {
            return await _repository.GetStatusIdByNameAsync(statusName, cancellationToken);
        }

        public async Task<int> GetCurrentStatusIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Shift allowance with ID {id} not found.");
            return entity.StatusId;
        }

        public async Task UpdateStatusAsync(int id, int newStatusId, int approvedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Shift allowance with ID {id} not found.");

            entity.StatusId = newStatusId;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approvedByUserId;

            var pendingHRId = await _repository.GetStatusIdByNameAsync("PendingHR", cancellationToken);
            var pendingFinanceId = await _repository.GetStatusIdByNameAsync("PendingFinance", cancellationToken);
            var closedId = await _repository.GetStatusIdByNameAsync("Closed", cancellationToken);

            if (newStatusId == pendingHRId)
            {
                entity.ReportingHeadApprovedBy = approvedByUserId;
            }
            else if (newStatusId == pendingFinanceId)
            {
                entity.HrmanagerApprovedBy = approvedByUserId;
            }
            else if (newStatusId == closedId)
            {
                entity.FinanceApprovedBy = approvedByUserId;
                entity.FinanceStatusId = newStatusId;
            }

            await _repository.UpdateAsync(entity, cancellationToken);
        }

    }
}
