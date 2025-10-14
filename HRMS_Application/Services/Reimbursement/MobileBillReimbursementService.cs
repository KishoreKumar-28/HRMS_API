using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Configuration;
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
    public class MobileBillReimbursementService : IMobileBillReimbursementService
    {
        private readonly IMobileBillReimbursementRepository _repository;
        private readonly IEmailSender _emailSender;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        public MobileBillReimbursementService(IMobileBillReimbursementRepository repository, IOptions<PermissionSettings> permissionSettings ,IEmailSender emailSender, CurrentUserAccessor user)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _user = user;
            _permissions = permissionSettings.Value;
        }

        public async Task<int> CreateAsync(MobileBillReimbursementDto dto, int userId, Guid companyId, short branchId, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            if (dto.Amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.", nameof(dto.Amount));

            if (string.IsNullOrWhiteSpace(dto.BillNo))
                throw new ArgumentException("Bill number is required.", nameof(dto.BillNo));

            if (string.IsNullOrWhiteSpace(dto.DocumentUrl))
                throw new ArgumentException("Document URL is required.", nameof(dto.DocumentUrl));

            if (string.IsNullOrWhiteSpace(dto.Description))
                throw new ArgumentException("Description is required.", nameof(dto.Description));

            int statusId = await _repository.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);

            var entity = new MobileBillReimbursement
            {
                UserId = userId,
                CompanyId = companyId,
                BranchId = branchId,
                Amount = dto.Amount,
                BillNo = dto.BillNo.Trim(),
                BillDate = dto.BillDate,
                BillPeriod = dto.BillPeriod,
                DocumentUrl = dto.DocumentUrl.Trim(),
                Description = dto.Description.Trim(),
                StatusId = statusId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            var reimbursementId = await _repository.CreateAsync(entity, cancellationToken);

            var creator = await _repository.GetUserByIdAsync(userId, cancellationToken);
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

                    await _emailSender.SendEmailAsync(reportingUser.Email, "Reimbursement Approval Request", emailBody, cancellationToken);
                }
            }

            return reimbursementId;
        }

        public async Task UpdateAsync(int id, MobileBillReimbursementDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Reimbursement with id {id} not found.");

            entity.Amount = dto.Amount;
            entity.BillNo = dto.BillNo;
            entity.BillDate = dto.BillDate;
            entity.BillPeriod = dto.BillPeriod;
            entity.DocumentUrl = dto.DocumentUrl;
            entity.Description = dto.Description;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = userId;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<MobileBillReimbursementDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default)
        {

            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return null;

            var statusName = await _repository.GetStatusNameByIdAsync(entity.StatusId, cancellationToken);

            return new MobileBillReimbursementDto
            {
                MobileBillReimbursementId = entity.MobileBillReimbursementId,
                Amount = entity.Amount,
                BillDate = (DateOnly)entity.BillDate,
                BillNo = entity.BillNo,
                DocumentUrl = entity.DocumentUrl!,
                Description = entity.Description!,
                ApprovalStatus = statusName,
                //FinanceStatus = entity.FinanceStatusId.HasValue
                //    ? await _repository.GetStatusNameByIdAsync(entity.FinanceStatusId.Value, cancellationToken)
                //    : null
            };
        }

        public async Task<(IEnumerable<MobileBillReimbursementDto> Items, int TotalCount)> GetAllAsync(
      Guid companyId,
      string? searchBillNo = null,
      int pageNumber = 1,
      int pageSize = 10,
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

            var query = _repository.Query().Where(e => e.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(searchBillNo))
            {
                var term = searchBillNo.ToLower();
                query = query.Where(e => e.BillNo.ToLower().Contains(term));
            }

            if (hasManagerPermission)
            {
                query = query.Where(x => x.StatusId == statusDeptHeadId);
            }
            else if (hasHRPermission)
            {
                query = query.Where(x => x.StatusId == statusHRId);
            }
            else if (hasFinancePermission)
            {
                query = query.Where(x => x.StatusId == statusFinanceId);
            }
            else
            {
                query = query.Where(x => x.UserId == userId);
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
                .Distinct();

            var statusNameDict = new Dictionary<int, string>();
            foreach (var id in allStatusIds)
            {
                try
                {
                    var name = await _repository.GetStatusNameByIdAsync(id, cancellationToken);
                    statusNameDict[id] = name;
                }
                catch
                {
                    statusNameDict[id] = "Unknown";
                }
            }

            var result = entities.Select(x => new MobileBillReimbursementDto
            {
                MobileBillReimbursementId = x.MobileBillReimbursementId,
                Amount = x.Amount,
                BillNo = x.BillNo,
                BillDate = (DateOnly)x.BillDate!,
                BillPeriod = (DateOnly)x.BillPeriod!,
                Description = x.Description,
                DocumentUrl = x.DocumentUrl,
                ApprovalStatus = statusNameDict.TryGetValue(x.StatusId, out var approvalStatus) ? approvalStatus : "Unknown",
                // Uncomment below if you want to return finance status separately:
                // FinanceStatus = x.FinanceStatusId.HasValue
                //     ? (statusNameDict.TryGetValue(x.FinanceStatusId.Value, out var financeStatus) ? financeStatus : "Pending")
                //     : "Pending"
            });

            return (result, totalCount);
        }

        public async Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Reimbursement with id {id} not found.");

            if (entity.CompanyId != companyId)
                throw new UnauthorizedAccessException("Not allowed to delete this reimbursement.");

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
                    entity.ReportingHeadStatusId = await _repository.GetStatusIdByNameAsync("Approved", cancellationToken);
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Pending HR", cancellationToken);

                    var hrManager = await _repository.GetUserByRoleAsync("HR Manager", cancellationToken);
                    if (hrManager != null)
                    {
                        string approvalUrl = $"https://yourfrontend.com/reimbursements/approve/{id}";
                        string emailBody = EmailTemplates.BuildReimbursementApprovalEmail(
                            hrManager.UserName,
                            creator.UserName,
                            entity.Amount.ToString("0.00"),
                            entity.Description,
                            approvalUrl
                        );
                        await _emailSender.SendEmailAsync(hrManager.Email, "Reimbursement Approval Request", emailBody, cancellationToken);
                    }
                    break;

                case "Pending HR":
                    entity.HrmanagerApprovedBy = approverId;
                    entity.HrmanagerStatusId = await _repository.GetStatusIdByNameAsync("Approved", cancellationToken);
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Pending Finance", cancellationToken);

                    var financeManager = await _repository.GetUserByRoleAsync("Finance Manager", cancellationToken);
                    if (financeManager != null)
                    {
                        string approvalUrl = $"https://yourfrontend.com/reimbursements/approve/{id}";
                        string emailBody = EmailTemplates.BuildReimbursementApprovalEmail(
                            financeManager.UserName,
                            creator.UserName,
                            entity.Amount.ToString("0.00"),
                            entity.Description,
                            approvalUrl
                        );
                        await _emailSender.SendEmailAsync(financeManager.Email, "Reimbursement Approval Request", emailBody, cancellationToken);
                    }
                    break;

                case "Pending Finance":
                    entity.FinanceApprovedBy = approverId;
                    entity.FinanceStatusId = await _repository.GetStatusIdByNameAsync("Approved", cancellationToken);
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Approved", cancellationToken);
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
                    entity.ReportingHeadStatusId = await _repository.GetStatusIdByNameAsync("Rejected", cancellationToken);
                    break;

                case "PendingHR":
                    entity.HrmanagerApprovedBy = approverId;
                    entity.HrmanagerStatusId = await _repository.GetStatusIdByNameAsync("Rejected", cancellationToken);
                    break;

                case "PendingFinance":
                    entity.FinanceApprovedBy = approverId;
                    entity.FinanceStatusId = await _repository.GetStatusIdByNameAsync("Rejected", cancellationToken);
                    break;

                default:
                    throw new InvalidOperationException("Reimbursement cannot be rejected in its current status.");
            }

            entity.StatusId = await _repository.GetStatusIdByNameAsync("Rejected", cancellationToken);
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<IEnumerable<MobileBillReimbursementDto>> GetPendingReimbursementsAsync(int userId, string statusName, CancellationToken cancellationToken = default)
        {
            int statusId = await _repository.GetStatusIdByNameAsync(statusName, cancellationToken);
            var list = await _repository.GetPendingByStatusAsync(statusId, cancellationToken);
            var userList = list.Where(r => r.UserId == userId);

            var result = new List<MobileBillReimbursementDto>();
            foreach (var e in userList)
            {
                result.Add(new MobileBillReimbursementDto
                {
                    MobileBillReimbursementId = e.MobileBillReimbursementId,
                    Amount = e.Amount,
                    BillDate = (DateOnly)e.BillDate,
                    BillPeriod = (DateOnly)e.BillPeriod,
                    BillNo = e.BillNo,
                    DocumentUrl = e.DocumentUrl!,
                    Description = e.Description!,
                    ApprovalStatus = await _repository.GetStatusNameByIdAsync(e.StatusId, cancellationToken),
                    //FinanceStatus = e.FinanceStatusId.HasValue
                    //    ? await _repository.GetStatusNameByIdAsync(e.FinanceStatusId.Value, cancellationToken)
                    //    : null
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

            var pendingHRId = await _repository.GetStatusIdByNameAsync("Pending HR", cancellationToken);
            var pendingFinanceId = await _repository.GetStatusIdByNameAsync("Pending Finance", cancellationToken);
            var closedId = await _repository.GetStatusIdByNameAsync("Approved", cancellationToken);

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
