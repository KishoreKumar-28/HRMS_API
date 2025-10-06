using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Reimbursement;

namespace HRMS_Application.Services.Reimbursement
{
    public class MobileBillReimbursementService : IMobileBillReimbursementService
    {
        private readonly IMobileBillReimbursementRepository _repository;

        public MobileBillReimbursementService(IMobileBillReimbursementRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<int> CreateAsync(MobileBillReimbursementDto dto, int userId, Guid companyId, short branchId, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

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

            return await _repository.CreateAsync(entity, cancellationToken);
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

        // Approve reimbursement (No role provided in interface, so simplified)
        public async Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Reimbursement with id {id} not found.");

            // Define next status based on current status
            var currentStatusName = await _repository.GetStatusNameByIdAsync(entity.StatusId, cancellationToken);
            string nextStatusName = currentStatusName switch
            {
                "PendingDeptHead" => "PendingHR",
                "PendingHR" => "PendingFinance",
                "PendingFinance" => "Closed",
                _ => throw new InvalidOperationException("Reimbursement cannot be approved in its current status.")
            };

            entity.StatusId = await _repository.GetStatusIdByNameAsync(nextStatusName, cancellationToken);
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        // Reject reimbursement
        public async Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException($"Reimbursement with id {id} not found.");

            entity.StatusId = await _repository.GetStatusIdByNameAsync("Rejected", cancellationToken);
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = approverId;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        // Get pending reimbursements assigned to a user (for example, reimbursements created by the user that are pending approval)
        public async Task<IEnumerable<MobileBillReimbursementDto>> GetPendingReimbursementsAsync(int userId, CancellationToken cancellationToken = default)
        {
            // Assuming "PendingDeptHead" status represents pending for the basic user
            int statusId = await _repository.GetStatusIdByNameAsync("PendingDeptHead", cancellationToken);
            var list = await _repository.GetPendingByStatusAsync(statusId, cancellationToken);

            // Return only reimbursements created by this user
            var userList = list.Where(r => r.UserId == userId);

            return userList.Select(MapToDto);
        }

        private static MobileBillReimbursementDto MapToDto(MobileBillReimbursement entity) =>
            new MobileBillReimbursementDto
            {
                Amount = entity.Amount,
                BillNo = entity.BillNo,
                BillDate = entity.BillDate,
                BillPeriod = entity.BillPeriod,
                DocumentUrl = entity.DocumentUrl,
                Description = entity.Description
            };
    }
}
