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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Reimbursement
{
    public class CertificateReimbursementService : ICertificateReimbursementService
    {
        private readonly ICertificateReimbursementRepository _repository;
        private readonly IEmailSender _emailSender;
        private readonly HRMSDbContext _context;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        public CertificateReimbursementService(ICertificateReimbursementRepository repository, IEmailSender emailSender, HRMSDbContext context, CurrentUserAccessor user, IOptions<PermissionSettings> permissionSettings)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _context = context;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        public async Task<int> CreateAsync(CertificateReimbursementDto dto, int createdBy, Guid companyId, short branchId, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            if (dto.Amount <= 0 || dto.Amount > 3000)
            {
                throw new ArgumentException("Amount must be greater than zero and less than or equal to 25,000.");
            }


            if (string.IsNullOrWhiteSpace(dto.CertificateName))
                throw new ArgumentException("Certificate name is required.");

            if (string.IsNullOrWhiteSpace(dto.DocumentUrl))
                throw new ArgumentException("Document URL is required.");

            int statusId = await _repository.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);

            var entity = new CertificateReimbursement
            {
                UserId = createdBy,
                CompanyId = companyId,
                BranchId = branchId,
                Amount = dto.Amount,
                TotalAmount = dto.TotalAmount,
                CertificateName = dto.CertificateName.Trim(),
                CertificateDate = dto.CertificateDate,
                DocumentUrl = dto.DocumentUrl.Trim(),
                Description = dto.Description?.Trim(),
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
                    string approvalUrl = $"https://yourfrontend.com/certificate-reimbursement/approve/{id}";
                    string emailBody = EmailTemplates.BuildReimbursementApprovalEmail(
                        reportingUser.UserName,
                        creator.UserName,
                        dto.Amount.ToString("0.00"),
                        dto.Description,
                        approvalUrl
                    );
                    await _emailSender.SendEmailAsync(reportingUser.Email, "Certificate Reimbursement Approval Request", emailBody, cancellationToken);
                }
            }

            return id;
        }

        public async Task UpdateAsync(int id, CertificateReimbursementDto dto, int editedBy, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Certificate reimbursement with id {id} not found.");

            entity.Amount = dto.Amount;
            entity.TotalAmount = dto.TotalAmount;
            entity.CertificateName = dto.CertificateName;
            entity.CertificateDate = dto.CertificateDate;
            entity.DocumentUrl = dto.DocumentUrl;
            entity.Description = dto.Description;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = editedBy;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<CertificateReimbursementDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return null;

            var statusName = await _repository.GetStatusNameByIdAsync(entity.StatusId, cancellationToken);

            return new CertificateReimbursementDto
            {
                CertificateReimbursementId = entity.CertificateReimbursementId,
                Amount = entity.Amount,
                TotalAmount = (decimal)entity.TotalAmount,
                CertificateName = entity.CertificateName ?? string.Empty,
                CertificateDate = (DateOnly)entity.CertificateDate,
                DocumentUrl = entity.DocumentUrl ?? string.Empty,
                Description = entity.Description,
                ApprovalStatus = statusName
            };
        }

        public async Task<(IEnumerable<CertificateReimbursementDto> Items, int TotalCount)> GetAllAsync(
        Guid companyId,
        string? searchCertificateName,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();

            var hasHRPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsHR, cancellationToken);
            var hasFinancePermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsFinance, cancellationToken);

            var statusDeptHeadId = await _repository.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);
            var statusHRId = await _repository.GetStatusIdByNameAsync("Pending HR", cancellationToken);
            var statusFinanceId = await _repository.GetStatusIdByNameAsync("Pending Finance", cancellationToken);

            var query = _context.CertificateReimbursements
                .Where(x => x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(searchCertificateName))
            {
                var term = searchCertificateName.ToLower();
                query = query.Where(x => !string.IsNullOrEmpty(x.CertificateName) && x.CertificateName.ToLower().Contains(term));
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
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var allStatusIds = entities
                .Select(e => e.StatusId)
                .Concat(entities.Where(e => e.FinanceStatusId.HasValue).Select(e => e.FinanceStatusId!.Value))
                .Distinct()
                .ToList();

            var statusDict = new Dictionary<int, string>();
            foreach (var sid in allStatusIds)
            {
                try
                {
                    var name = await _repository.GetStatusNameByIdAsync(sid, cancellationToken);
                    statusDict[sid] = name;
                }
                catch
                {
                    statusDict[sid] = "Unknown";
                }
            }

            var dtos = entities.Select(e => new CertificateReimbursementDto
            {
                CertificateReimbursementId = e.CertificateReimbursementId,
                Amount = e.Amount,
                TotalAmount = (decimal)e.TotalAmount,
                CertificateName = e.CertificateName ?? string.Empty,
                CertificateDate = (DateOnly)e.CertificateDate,
                DocumentUrl = e.DocumentUrl ?? string.Empty,
                Description = e.Description ?? string.Empty,
                ApprovalStatus = statusDict.TryGetValue(e.StatusId, out var status) ? status : "Unknown",
                //FinanceStatus = e.FinanceStatusId.HasValue
                //    ? (statusDict.TryGetValue(e.FinanceStatusId.Value, out var financeStatus) && financeStatus == "Approved"
                //        ? financeStatus
                //        : "Pending")
                //    : "Pending"
            });

            return (dtos, totalCount);
        }



        public async Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Certificate reimbursement with id {id} not found.");

            await _repository.DeleteAsync(id, cancellationToken);
        }

        public async Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Certificate reimbursement with id {id} not found.");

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
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Approved", cancellationToken);
                    entity.FinanceStatusId = entity.StatusId;
                    break;

                default:
                    throw new InvalidOperationException("Certificate reimbursement cannot be approved in its current status.");
            }

            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;
            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Certificate reimbursement with id {id} not found.");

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
                    throw new InvalidOperationException("Certificate reimbursement cannot be rejected in its current status.");
            }

            entity.StatusId = await _repository.GetStatusIdByNameAsync("Rejected", cancellationToken);
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<IEnumerable<CertificateReimbursementDto>> GetPendingReimbursementsAsync(int userId, CancellationToken cancellationToken = default)
        {
            int statusId = await _repository.GetStatusIdByNameAsync("PendingDeptHead", cancellationToken);
            var list = await _repository.GetPendingByStatusAsync(statusId, cancellationToken);
            var userList = list.Where(r => r.UserId == userId);

            var result = new List<CertificateReimbursementDto>();

            foreach (var e in userList)
            {
                var dto = new CertificateReimbursementDto
                {
                    CertificateReimbursementId = e.CertificateReimbursementId,
                    Amount = e.Amount,
                    TotalAmount = (decimal)e.TotalAmount,
                    CertificateName = e.CertificateName ?? string.Empty,
                    CertificateDate = (DateOnly)e.CertificateDate,
                    DocumentUrl = e.DocumentUrl ?? string.Empty,
                    Description = e.Description,
                    ApprovalStatus = await _repository.GetStatusNameByIdAsync(e.StatusId, cancellationToken),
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
            if (entity == null) throw new KeyNotFoundException($"Certificate reimbursement with ID {id} not found.");
            return entity.StatusId;
        }

        public async Task UpdateStatusAsync(int id, int newStatusId, int approvedByUserId, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) throw new KeyNotFoundException($"Certificate reimbursement with ID {id} not found.");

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

        public async Task<int> GetCreatorReportingToAsync(int reimbursementId, CancellationToken cancellationToken)
        {
            var reimbursement = await _repository.GetByIdAsync(reimbursementId, cancellationToken);
            if (reimbursement == null)
                throw new KeyNotFoundException($"Reimbursement with id {reimbursementId} not found.");

            var creator = await _repository.GetUserByIdAsync(reimbursement.UserId, cancellationToken);
            if (creator == null)
                throw new KeyNotFoundException("Creator not found.");

            return (int)creator.ReportingTo;
        }
    }

}
