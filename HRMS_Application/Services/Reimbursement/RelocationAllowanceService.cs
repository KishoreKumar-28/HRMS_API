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
using System.Security;

namespace HRMS_Application.Services.Reimbursement
{
    public class RelocationAllowanceService : IRelocationAllowanceService
    {
        private readonly IRelocationAllowanceRepository _repository;
        private readonly IEmailSender _emailSender;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;
        private readonly HRMSDbContext _context;

        public RelocationAllowanceService(IRelocationAllowanceRepository repository, 
            IEmailSender emailSender, CurrentUserAccessor user, IOptions<PermissionSettings> permissionSettings ,
            HRMSDbContext context)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _user = user;
            _permissions = permissionSettings.Value;
            _context = context;
        }

        public async Task<int> CreateAsync(RelocationAllowanceDto dto, int createdBy, Guid companyId, short branchId, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.Amount <= 0 || dto.Amount > 25000)
            {
                throw new ArgumentException("Amount must be greater than zero and less than or equal to 25,000.");
            }

            if (string.IsNullOrWhiteSpace(dto.BillNo)) throw new ArgumentException("Bill number is required.");
            if (string.IsNullOrWhiteSpace(dto.DocumentUrl)) throw new ArgumentException("Document URL is required.");
            if (string.IsNullOrWhiteSpace(dto.Description)) throw new ArgumentException("Description is required.");

            int statusId = await _repository.GetStatusIdByNameAsync("PendingDeptHead", cancellationToken);

            var entity = new RelocationAllowance
            {
                UserId = createdBy,
                CompanyId = companyId,
                BranchId = branchId,
                Amount = dto.Amount,
                TotalAmount = dto.TotalAmount,
                BillNo = dto.BillNo.Trim(),
                BillDate = dto.BillDate,
                DocumentUrl = dto.DocumentUrl.Trim(),
                Description = dto.Description.Trim(),
                StatusId = statusId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            var id = await _repository.CreateAsync(entity, cancellationToken);

            var creator = await _repository.GetUserByIdAsync(createdBy, cancellationToken);
            if (creator?.ReportingTo != null)
            {
                var reportingUser = await _repository.GetUserByIdAsync(creator.ReportingTo.Value, cancellationToken);
                if (reportingUser != null)
                {
                    string approvalUrl = $"https://yourfrontend.com/relocation/approve/{id}";
                    string emailBody = EmailTemplates.BuildReimbursementApprovalEmail(
                        reportingUser.UserName,
                        creator.UserName,
                        dto.Amount.ToString("0.00"),
                        dto.Description,
                        approvalUrl
                    );
                    await _emailSender.SendEmailAsync(reportingUser.Email, "Relocation Allowance Approval Request", emailBody, cancellationToken);
                }
            }

            return id;
        }

        public async Task UpdateAsync(int id, RelocationAllowanceDto dto, int editedBy, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Relocation allowance with id {id} not found.");

            entity.Amount = dto.Amount;
            entity.TotalAmount = dto.TotalAmount;
            entity.BillNo = dto.BillNo;
            entity.BillDate = dto.BillDate;
            entity.DocumentUrl = dto.DocumentUrl;
            entity.Description = dto.Description;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = editedBy;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<RelocationAllowanceDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return null;

            var statusName = await _repository.GetStatusNameByIdAsync(entity.StatusId, cancellationToken);

            return new RelocationAllowanceDto
            {
                RelocationAllowancesId = entity.RelocationAllowancesId,
                Amount = entity.Amount,
                TotalAmount = (decimal)entity.TotalAmount,
                BillNo = entity.BillNo ?? string.Empty,
                BillDate = (DateOnly)entity.BillDate,
                DocumentUrl = entity.DocumentUrl!,
                Description = entity.Description!,
                ApprovalStatus = statusName,
                //FinanceStatus = entity.FinanceStatusId.HasValue
                //    ? await _repository.GetStatusNameByIdAsync(entity.FinanceStatusId.Value, cancellationToken)
                //    : null

            };
        }

        public async Task<(IEnumerable<RelocationAllowanceDto> Items, int TotalCount)> GetAllAsync(
    Guid companyId,
    string? searchBillNo = null,
    int pageNumber = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();

            var hasHRPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsHR, cancellationToken);
            var hasFinancePermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsFinance, cancellationToken);

            var statusDeptHeadId = await _repository.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);
            var statusHRId = await _repository.GetStatusIdByNameAsync("Pending HR", cancellationToken);
            var statusFinanceId = await _repository.GetStatusIdByNameAsync("Pending Finance", cancellationToken);

            var query = _repository.Query().Where(e => e.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(searchBillNo))
            {
                var term = searchBillNo.ToLower();
                query = query.Where(e => e.BillNo.ToLower().Contains(term));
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
                .OrderByDescending(e => e.CreatedAt)          
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var allStatusIds = entities
                .Select(e => e.StatusId)
                .Concat(entities.Where(e => e.FinanceStatusId.HasValue).Select(e => e.FinanceStatusId!.Value))
                .Distinct()
                .ToList();

            var statusTasks = allStatusIds.Select(id => _repository.GetStatusNameByIdAsync(id, cancellationToken));
            var statusNames = await Task.WhenAll(statusTasks);
            var statusNameDict = allStatusIds.Zip(statusNames, (id, name) => new { id, name })
                                             .ToDictionary(x => x.id, x => x.name);

            var dtos = entities.Select(e => new RelocationAllowanceDto
            {
                RelocationAllowancesId = e.RelocationAllowancesId,
                Amount = e.Amount,
                TotalAmount = (decimal)e.TotalAmount,
                BillNo = e.BillNo ?? string.Empty,
                BillDate = e.BillDate.HasValue ? (DateOnly)e.BillDate : default,
                DocumentUrl = e.DocumentUrl ?? string.Empty,
                Description = e.Description ?? string.Empty,
                ApprovalStatus = statusNameDict.TryGetValue(e.StatusId, out var approvalStatus)
                    ? approvalStatus
                    : "Unknown",
                FinanceStatus = e.FinanceStatusId.HasValue
                    ? (statusNameDict.TryGetValue(e.FinanceStatusId.Value, out var financeStatus) && financeStatus == "Approved"
                        ? financeStatus
                        : "Pending")
                    : "Pending"
            });

            return (dtos, totalCount);
        }


        public async Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Relocation allowance with id {id} not found.");
            await _repository.DeleteAsync(id, cancellationToken);
        }

        public async Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Relocation allowance with id {id} not found.");

            var creator = await _repository.GetUserByIdAsync(entity.UserId, cancellationToken);
            if (creator == null) throw new KeyNotFoundException("Creator not found.");

            var currentStatusName = await _repository.GetStatusNameByIdAsync(entity.StatusId, cancellationToken);

            switch (currentStatusName)
            {
                case "Pending Dept Head":
                    if (approverId != creator.ReportingTo)
                        throw new UnauthorizedAccessException("Only the reporting head can approve this stage.");
                    entity.ReportingHeadApprovedBy = approverId;
                    entity.ReportingHeadApprovedAt = DateTime.UtcNow;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Pending HR", cancellationToken);
                    break;

                case "Pending HR":
                    entity.HrmanagerApprovedBy = approverId;
                    entity.HrmanagerApprovedAt = DateTime.UtcNow;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Pending Finance", cancellationToken);
                    break;

                case "Pending Finance":
                    entity.FinanceApprovedBy = approverId;
                    entity.FinanceApprovedAt = DateTime.UtcNow;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Closed", cancellationToken);
                    entity.FinanceStatusId = entity.StatusId;
                    break;

                default:
                    throw new InvalidOperationException("Relocation allowance cannot be approved in its current status.");
            }

            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;
            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Relocation allowance with id {id} not found.");

            var creator = await _repository.GetUserByIdAsync(entity.UserId, cancellationToken);
            if (creator == null) throw new KeyNotFoundException("Creator not found.");

            var currentStatusName = await _repository.GetStatusNameByIdAsync(entity.StatusId, cancellationToken);

            switch (currentStatusName)
            {
                case "PendingDeptHead":
                    if (approverId != creator.ReportingTo)
                        throw new UnauthorizedAccessException("Only the reporting head can reject this stage.");
                    entity.ReportingHeadApprovedBy = approverId;
                    entity.ReportingHeadApprovedAt = DateTime.UtcNow;
                    break;

                case "PendingHR":
                    entity.HrmanagerApprovedBy = approverId;
                    entity.HrmanagerApprovedAt = DateTime.UtcNow;
                    break;

                case "PendingFinance":
                    entity.FinanceApprovedBy = approverId;
                    entity.FinanceApprovedAt = DateTime.UtcNow;
                    break;

                default:
                    throw new InvalidOperationException("Relocation allowance cannot be rejected in its current status.");
            }

            entity.StatusId = await _repository.GetStatusIdByNameAsync("Rejected", cancellationToken);
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<IEnumerable<RelocationAllowanceDto>> GetPendingReimbursementsAsync(int userId, CancellationToken cancellationToken = default)
        {
            int statusId = await _repository.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);
            var list = await _repository.GetPendingByStatusAsync(statusId, cancellationToken);
            var userList = list.Where(r => r.UserId == userId);

            var result = new List<RelocationAllowanceDto>();

            foreach (var e in userList)
            {
                var dto = new RelocationAllowanceDto
                {
                    RelocationAllowancesId = e.RelocationAllowancesId,
                    Amount = e.Amount,
                    TotalAmount = (decimal)e.TotalAmount,
                    BillNo = e.BillNo ?? string.Empty,
                    BillDate = (DateOnly)e.BillDate ,
                    DocumentUrl = e.DocumentUrl!,
                    Description = e.Description!,
                    ApprovalStatus = await _repository.GetStatusNameByIdAsync(e.StatusId, cancellationToken),
                    FinanceStatus = e.FinanceStatusId.HasValue
                        ? await _repository.GetStatusNameByIdAsync(e.FinanceStatusId.Value, cancellationToken)
                        : null
                };

                result.Add(dto);
            }

            return result;
        }


        public async Task<int> GetStatusIdByNameAsync(string statusName, CancellationToken cancellationToken)
            => await _repository.GetStatusIdByNameAsync(statusName, cancellationToken);

        public async Task<int> GetCurrentStatusIdAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Relocation allowance with ID {id} not found.");
            return entity.StatusId;
        }

        public async Task UpdateStatusAsync(int id, int newStatusId, int approvedByUserId, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Relocation allowance with ID {id} not found.");

            entity.StatusId = newStatusId;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approvedByUserId;

            // Optionally set appropriate ApprovedBy depending on newStatusId
            var pendingHRId = await _repository.GetStatusIdByNameAsync("Pending HR", cancellationToken);
            var pendingFinanceId = await _repository.GetStatusIdByNameAsync("Pending Finance", cancellationToken);
            var closedId = await _repository.GetStatusIdByNameAsync("Closed", cancellationToken);

            if (newStatusId == pendingHRId)
            {
                entity.ReportingHeadApprovedBy = approvedByUserId;
                entity.ReportingHeadApprovedAt = DateTime.UtcNow;
            }
            else if (newStatusId == pendingFinanceId)
            {
                entity.HrmanagerApprovedBy = approvedByUserId;
                entity.HrmanagerApprovedAt = DateTime.UtcNow;
            }
            else if (newStatusId == closedId)
            {
                entity.FinanceApprovedBy = approvedByUserId;
                entity.FinanceApprovedAt = DateTime.UtcNow;
                entity.FinanceStatusId = newStatusId;
            }

            await _repository.UpdateAsync(entity, cancellationToken);
        }
    }
}
