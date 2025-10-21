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
    public class LocalConveyanceService : ILocalConveyanceService
    {
        private readonly ILocalConveyanceRepository _repository;
        private readonly IEmailSender _emailSender;
        private readonly HRMSDbContext _context;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        public LocalConveyanceService(ILocalConveyanceRepository repository, IEmailSender emailSender, HRMSDbContext context, CurrentUserAccessor user, IOptions<PermissionSettings> permissionSettings)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _context = context;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        public async Task<int> CreateAsync(LocalConveyanceDto dto, int createdBy, Guid companyId, short branchId, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.Amount <= 0) throw new ArgumentException("Amount must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.BillNo)) throw new ArgumentException("Bill number is required.");
            if (string.IsNullOrWhiteSpace(dto.DocumentUrl)) throw new ArgumentException("Document URL is required.");
            if (string.IsNullOrWhiteSpace(dto.Description)) throw new ArgumentException("Description is required.");

            int statusId = await _repository.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);

            var entity = new LocalConveyance
            {
                UserId = createdBy,
                CompanyId = companyId,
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

            var conveyanceId = await _repository.CreateAsync(entity, cancellationToken);

            var creator = await _repository.GetUserByIdAsync(createdBy, cancellationToken);
            if (creator?.ReportingTo != null)
            {
                var reportingUser = await _repository.GetUserByIdAsync(creator.ReportingTo.Value, cancellationToken);
                if (reportingUser != null)
                {
                    string approvalUrl = $"https://yourfrontend.com/conveyance/approve/{conveyanceId}";
                    string emailBody = EmailTemplates.BuildReimbursementApprovalEmail(
                        reportingUser.UserName,
                        creator.UserName,
                        dto.Amount.ToString("0.00"),
                        dto.Description,
                        approvalUrl
                    );

                    await _emailSender.SendEmailAsync(reportingUser.Email, "Local Conveyance Approval Request", emailBody, cancellationToken);
                }
            }

            return conveyanceId;
        }

        public async Task UpdateAsync(int id, LocalConveyanceDto dto, int editedBy, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Conveyance with id {id} not found.");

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

        public async Task<LocalConveyanceDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<(IEnumerable<LocalConveyanceDto> Items, int TotalCount)> GetAllAsync(
     Guid companyId,
     LocalConveyanceQueryParameters queryParams,
     CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();

            var hasManagerPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsManager, cancellationToken);
            var hasHRPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsHR, cancellationToken);
            var hasFinancePermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsFinance, cancellationToken);

            var statusDeptHeadId = await _repository.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);
            var statusHRId = await _repository.GetStatusIdByNameAsync("Pending HR", cancellationToken);
            var statusFinanceId = await _repository.GetStatusIdByNameAsync("Pending Finance", cancellationToken);

            var query = _context.LocalConveyances.Where(x => x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(queryParams.SearchBillNo))
            {
                var term = queryParams.SearchBillNo.ToLower();
                query = query.Where(e =>
                    (!string.IsNullOrEmpty(e.BillNo) && e.BillNo.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(e.Description) && e.Description.ToLower().Contains(term)));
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

            var totalCount = await query.CountAsync(cancellationToken);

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
            foreach (var sid in allStatusIds)
            {
                try
                {
                    var name = await _repository.GetStatusNameByIdAsync(sid, cancellationToken);
                    statusNameDict[sid] = name;
                }
                catch
                {
                    statusNameDict[sid] = "Unknown";
                }
            }

            var result = entities.Select(x => new LocalConveyanceDto
            {
                LocalConveyanceId = x.LocalConveyanceId,
                Amount = x.Amount,
                TotalAmount = x.TotalAmount,
                BillNo = x.BillNo,
                BillDate = (DateOnly)x.BillDate!,
                BillPeriod = (DateOnly)x.BillPeriod!,
                DocumentUrl = x.DocumentUrl ?? string.Empty,
                Description = x.Description ?? string.Empty,
                ApprovalStatus = statusNameDict.TryGetValue(x.StatusId, out var status) ? status : "Unknown",
            });

            return (result, totalCount);
        }


        public async Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Conveyance with id {id} not found.");
            await _repository.DeleteAsync(id, cancellationToken);
        }

        public async Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Conveyance with id {id} not found.");

            var creator = await _repository.GetUserByIdAsync(entity.UserId, cancellationToken);
            if (creator == null) throw new KeyNotFoundException("Creator not found.");

            var currentStatusName = await _repository.GetStatusNameByIdAsync(entity.StatusId, cancellationToken);

            switch (currentStatusName)
            {
                case "Pending Dept Head":
                    if (approverId != creator.ReportingTo)
                        throw new UnauthorizedAccessException("Only the reporting head can approve this stage.");
                    entity.ReportingHeadApprovedBy = approverId;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Pending HR", cancellationToken);
                    break;

                case "PendingHR":
                    entity.HrmanagerApprovedBy = approverId;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Pending Finance", cancellationToken);
                    break;

                case "PendingFinance":
                    entity.FinanceApprovedBy = approverId;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Closed", cancellationToken);
                    entity.FinanceStatusId = entity.StatusId;
                    break;

                default:
                    throw new InvalidOperationException("Conveyance cannot be approved in its current status.");
            }

            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;
            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Conveyance with id {id} not found.");

            var creator = await _repository.GetUserByIdAsync(entity.UserId, cancellationToken);
            if (creator == null) throw new KeyNotFoundException("Creator not found.");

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
                    throw new InvalidOperationException("Conveyance cannot be rejected in its current status.");
            }

            entity.StatusId = await _repository.GetStatusIdByNameAsync("Rejected", cancellationToken);
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;
            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<IEnumerable<LocalConveyanceDto>> GetPendingReimbursementsAsync(int userId, CancellationToken cancellationToken = default)

        {
            int statusId = await _repository.GetStatusIdByNameAsync("PendingDeptHead", cancellationToken);
            var list = await _repository.GetPendingByStatusAsync(statusId, cancellationToken);
            var userList = list.Where(r => r.UserId == userId);

            return userList.Select(MapToDto);
        }

        private static LocalConveyanceDto MapToDto(LocalConveyance entity) =>
            new LocalConveyanceDto
            {
                LocalConveyanceId = entity.LocalConveyanceId,
                Amount = entity.Amount,
                TotalAmount = entity.TotalAmount,
                BillNo = entity.BillNo,
                BillDate = (DateOnly)entity.BillDate!,
                BillPeriod = (DateOnly)entity.BillPeriod!,
                DocumentUrl = entity.DocumentUrl!,
                Description = entity.Description!
            };


        public async Task<int> GetStatusIdByNameAsync(string statusAction, CancellationToken cancellationToken)
        {
            return await _repository.GetStatusIdByNameAsync(statusAction, cancellationToken);
        }

        public async Task<int> GetCurrentStatusIdAsync(int reimbursementId, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(reimbursementId, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Reimbursement with ID {reimbursementId} not found.");
            return entity.StatusId;
        }

        public async Task UpdateStatusAsync(int reimbursementId, int newStatusId, int approvedByUserId, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(reimbursementId, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Reimbursement with ID {reimbursementId} not found.");

            entity.StatusId = newStatusId;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approvedByUserId;

            // Optional: Set ApprovedBy role-wise (can enhance based on status)
            if (newStatusId == await _repository.GetStatusIdByNameAsync("PendingHR", cancellationToken))
            {
                entity.ReportingHeadApprovedBy = approvedByUserId;
            }
            else if (newStatusId == await _repository.GetStatusIdByNameAsync("PendingFinance", cancellationToken))
            {
                entity.HrmanagerApprovedBy = approvedByUserId;
            }
            else if (newStatusId == await _repository.GetStatusIdByNameAsync("Closed", cancellationToken))
            {
                entity.FinanceApprovedBy = approvedByUserId;
                entity.FinanceStatusId = newStatusId;
            }

            await _repository.UpdateAsync(entity, cancellationToken);
        }

    }
}
