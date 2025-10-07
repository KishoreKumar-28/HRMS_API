using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Infrastructure.Interfaces.Reimbursement;

namespace HRMS_Application.Services.Reimbursement
{
    public class MobileBillReimbursementService : IMobileBillReimbursementService
    {
        private readonly IMobileBillReimbursementRepository _repository;
        private readonly IEmailSender _emailSender;

        public MobileBillReimbursementService(IMobileBillReimbursementRepository repository, IEmailSender emailSender)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
        }

        public async Task<int> CreateAsync(MobileBillReimbursementDto dto, int userId, Guid companyId, short branchId, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            if (dto.Amount > 600)
                throw new InvalidOperationException("Reimbursement amount cannot exceed 600.");

            int statusId = await _repository.GetStatusIdByNameAsync("PendingDeptHead", cancellationToken);

            var entity = new MobileBillReimbursement
            {
                UserId = userId,
                CompanyId = companyId,
                BranchId = branchId,
                Amount = dto.Amount,
                BillNo = dto.BillNo,
                BillDate = dto.BillDate,
                BillPeriod = dto.BillPeriod,
                DocumentUrl = dto.DocumentUrl,
                Description = dto.Description,
                StatusId = statusId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            var reimbursementId = await _repository.CreateAsync(entity, cancellationToken);

            // Notify Reporting Manager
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
            if (entity == null || entity.CompanyId != companyId)
                return null;

            return MapToDto(entity);
        }

        public async Task<IEnumerable<MobileBillReimbursementDto>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default)
        {
            var entities = await _repository.GetAllAsync(companyId, cancellationToken);
            return entities.Select(MapToDto);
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
                case "PendingDeptHead":
                    if (approverId != creator.ReportingTo)
                        throw new UnauthorizedAccessException("Only the reporting head can approve this stage.");

                    entity.ReportingHeadApprovedBy = approverId;
                    entity.ReportingHeadStatusId = await _repository.GetStatusIdByNameAsync("Approved", cancellationToken);
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("PendingHR", cancellationToken);

                    // Notify HR Manager
                    var hrManager = await _repository.GetUserByRoleAsync("HRManager", cancellationToken);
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

                case "PendingHR":
                    entity.HrmanagerApprovedBy = approverId;
                    entity.HrmanagerStatusId = await _repository.GetStatusIdByNameAsync("Approved", cancellationToken);
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("PendingFinance", cancellationToken);

                    // Notify Finance Manager
                    var financeManager = await _repository.GetUserByRoleAsync("FinanceManager", cancellationToken);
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

                case "PendingFinance":
                    entity.FinanceApprovedBy = approverId;
                    entity.FinanceStatusId = await _repository.GetStatusIdByNameAsync("Closed", cancellationToken);
                    entity.StatusId = await _repository.GetStatusIdByNameAsync("Closed", cancellationToken);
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

        public async Task<IEnumerable<MobileBillReimbursementDto>> GetPendingReimbursementsAsync(int userId, CancellationToken cancellationToken = default)
        {
            int statusId = await _repository.GetStatusIdByNameAsync("PendingDeptHead", cancellationToken);
            var list = await _repository.GetPendingByStatusAsync(statusId, cancellationToken);
            var userList = list.Where(r => r.UserId == userId);

            return userList.Select(MapToDto);
        }

        private static MobileBillReimbursementDto MapToDto(MobileBillReimbursement entity) =>
            new MobileBillReimbursementDto
            {
                Amount = entity.Amount,
                BillNo = entity.BillNo,
                BillDate = (DateOnly)entity.BillDate!,
                BillPeriod = (DateOnly)entity.BillPeriod!,
                DocumentUrl = entity.DocumentUrl!,
                Description = entity.Description!
            };
    }
}
