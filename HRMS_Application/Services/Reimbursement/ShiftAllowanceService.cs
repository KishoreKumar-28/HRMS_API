using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Infrastructure.Interfaces.Reimbursement;

namespace HRMS_Application.Services.Reimbursement
{
    public class ShiftAllowanceService : IShiftAllowanceService
    {
        private readonly IShiftAllowanceRepository _repository;
        private readonly IEmailSender _emailSender;

        public ShiftAllowanceService(IShiftAllowanceRepository repository, IEmailSender emailSender)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
        }

        public async Task<int> CreateAsync(ShiftAllowanceDto dto, int createdBy, Guid companyId, short branchId, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.Amount <= 0) throw new ArgumentException("Amount must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.DocumentUrl)) throw new ArgumentException("Document URL is required.");
            if (string.IsNullOrWhiteSpace(dto.Description)) throw new ArgumentException("Description is required.");

            int statusId = await _repository.GetStatusIdByNameAsync("PendingDeptHead", cancellationToken);

            var entity = new ShiftAllowance
            {
                UserId = createdBy,
                CompanyId = companyId,
                BranchId = branchId,
                Amount = dto.Amount,
                TotalAmount = dto.TotalAmount,
                Period = dto.Period,
                Date = dto.Date,
                DocumentUrl = dto.DocumentUrl.Trim(),
                Description = dto.Description.Trim(),
                StatusId = statusId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            var id = await _repository.CreateAsync(entity, cancellationToken);

            // Optionally: send email to reporting manager
            var creator = await _repository.GetUserByIdAsync(createdBy, cancellationToken);
            if (creator?.ReportingTo != null)
            {
                var reportingUser = await _repository.GetUserByIdAsync(creator.ReportingTo.Value, cancellationToken);
                if (reportingUser != null)
                {
                    string approvalUrl = $"https://yourfrontend.com/shiftallowance/approve/{id}";
                    string emailBody = EmailTemplates.BuildReimbursementApprovalEmail(
                        reportingUser.UserName,
                        creator.UserName,
                        dto.Amount.ToString("0.00"),
                        dto.Description,
                        approvalUrl
                    );
                    await _emailSender.SendEmailAsync(reportingUser.Email, "Shift Allowance Approval Request", emailBody, cancellationToken);
                }
            }

            return id;
        }

        public async Task UpdateAsync(int id, ShiftAllowanceDto dto, int editedBy, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Shift allowance with id {id} not found.");

            entity.Amount = dto.Amount;
            entity.TotalAmount = dto.TotalAmount;
            entity.Period = dto.Period;
            entity.Date = dto.Date;
            entity.DocumentUrl = dto.DocumentUrl;
            entity.Description = dto.Description;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = editedBy;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<ShiftAllowanceDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return null;

            var statusName = await _repository.GetStatusNameByIdAsync(entity.StatusId, cancellationToken);

            return new ShiftAllowanceDto
            {
                ShiftAllowancesId = entity.ShiftAllowancesId,
                Amount = entity.Amount,
                TotalAmount = entity.TotalAmount,
                Period = entity.Period,
                Date = entity.Date,
                DocumentUrl = entity.DocumentUrl!,
                Description = entity.Description!,
                ApprovalStatus = statusName,
                FinanceStatus = entity.FinanceStatusId.HasValue
                    ? await _repository.GetStatusNameByIdAsync(entity.FinanceStatusId.Value, cancellationToken)
                    : null
            };
        }

        public async Task<(IEnumerable<ShiftAllowanceDto> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            string? searchTerm,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var (entities, totalCount) = await _repository.GetAllAsync(companyId, searchTerm, pageNumber, pageSize, cancellationToken);

            // Gather status ids
            var statusIds = entities.Select(e => e.StatusId).Distinct().ToList();
            var financeIds = entities.Where(e => e.FinanceStatusId.HasValue).Select(e => e.FinanceStatusId!.Value).Distinct().ToList();
            var allIds = statusIds.Union(financeIds).ToList();
            var statusNameDict = new Dictionary<int, string>();
            var statusDict = new Dictionary<int, string>();
            foreach (var sid in allIds)
            {
                statusDict[sid] = await _repository.GetStatusNameByIdAsync(sid, cancellationToken);
            }

            var result = entities.Select(e => new ShiftAllowanceDto
            {
                ShiftAllowancesId = e.ShiftAllowancesId,
                Amount = e.Amount,
                TotalAmount = e.TotalAmount,
                Period = e.Period,
                Date = e.Date,
                DocumentUrl = e.DocumentUrl ?? string.Empty,
                Description = e.Description ?? string.Empty,
                ApprovalStatus = statusDict.TryGetValue(e.StatusId, out var st) ? st : "Unknown",
                FinanceStatus = e.FinanceStatusId.HasValue
                 ? (statusNameDict.TryGetValue(e.FinanceStatusId.Value, out var financeStatus) && financeStatus == "Approved"
                     ? financeStatus
                     : "Pending")
                 : "Pending"
            });

            return (result, totalCount);
        }

        public async Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Shift allowance with id {id} not found.");
            await _repository.DeleteAsync(id, cancellationToken);
        }

        public async Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Shift allowance with id {id} not found.");

            var creator = await _repository.GetUserByIdAsync(entity.UserId, cancellationToken);
            if (creator == null) throw new KeyNotFoundException("Creator not found.");

            var currentStatusName = await _repository.GetStatusNameByIdAsync(entity.StatusId, cancellationToken);

            switch (currentStatusName)
            {
                case "PendingDeptHead":
                    if (approverId != creator.ReportingTo)
                        throw new UnauthorizedAccessException("Only the reporting head can approve this stage.");
                    entity.ReportingHeadApprovedBy = approverId;
                    entity.ReportingHeadApprovedAt = DateTime.UtcNow;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("PendingHR", cancellationToken);
                    break;

                case "PendingHR":
                    entity.HrmanagerApprovedBy = approverId;
                    entity.HrmanagerApprovedAt = DateTime.UtcNow;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("PendingFinance", cancellationToken);
                    break;

                case "PendingFinance":
                    entity.FinanceApprovedBy = approverId;
                    entity.FinanceApprovedAt = DateTime.UtcNow;
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Closed", cancellationToken);
                    entity.FinanceStatusId = entity.StatusId;
                    break;

                default:
                    throw new InvalidOperationException("Cannot approve this shift allowance in its current status.");
            }

            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;
            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Shift allowance with id {id} not found.");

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
                    throw new InvalidOperationException("Cannot reject this shift allowance in its current status.");
            }

            entity.StatusId = await _repository.GetStatusIdByNameAsync("Rejected", cancellationToken);
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<IEnumerable<ShiftAllowanceDto>> GetPendingReimbursementsAsync(int userId, CancellationToken cancellationToken = default)
        {
            int statusId = await _repository.GetStatusIdByNameAsync("PendingDeptHead", cancellationToken);
            var list = await _repository.GetPendingByStatusAsync(statusId, cancellationToken);
            var userList = list.Where(r => r.UserId == userId);

            var result = new List<ShiftAllowanceDto>();
            foreach (var e in userList)
            {
                result.Add(new ShiftAllowanceDto
                {
                    ShiftAllowancesId = e.ShiftAllowancesId,
                    Amount = e.Amount,
                    TotalAmount = e.TotalAmount,
                    Period = e.Period,
                    Date = e.Date,
                    DocumentUrl = e.DocumentUrl!,
                    Description = e.Description!,
                    ApprovalStatus = await _repository.GetStatusNameByIdAsync(e.StatusId, cancellationToken),
                    FinanceStatus = e.FinanceStatusId.HasValue
                        ? await _repository.GetStatusNameByIdAsync(e.FinanceStatusId.Value, cancellationToken)
                        : null
                });
            }

            return result;
        }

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
