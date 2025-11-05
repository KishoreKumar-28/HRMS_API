using HRMS_Application.Interfaces;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services
{
    public class ShiftChangeRequestService : IShiftChangeRequestService
    {
        private readonly IShiftChangeRequestRepo _repo;

        public ShiftChangeRequestService(IShiftChangeRequestRepo repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        /// <summary>
        /// Creates a new shift change request for the logged-in user.
        /// </summary>
        public async Task<ShiftChangeResponseDto> RequestShiftChangeAsync(
            ShiftChangeRequestDto dto,
            int currentUserId,
            CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Request payload cannot be null.");

            if (dto.AssignShiftId <= 0)
                throw new ArgumentException("AssignShiftId is required.");

            if (dto.RequestedShiftId <= 0)
                throw new ArgumentException("RequestedShiftId is required.");

            var exists = await _repo.ExistsAsync(dto.AssignShiftId, dto.ShiftDate, cancellationToken);
            if (exists)
                throw new InvalidOperationException("A shift change request already exists for this date.");

            // ✅ Create new entity (user ID and created by come from logged-in user)
            var entity = new ShiftChangeRequest
            {
                UserId = currentUserId,
                AssignShiftId = dto.AssignShiftId,
                CurrentShiftId = dto.CurrentShiftId,
                RequestedShiftId = dto.RequestedShiftId,
                ShiftDate = dto.ShiftDate,
                Reason = dto.Reason,
                Status = "Pending",
                ManagerId = dto.ManagerId, // optionally determined from hierarchy later
                CreatedBy = currentUserId,
                CreatedAt = DateTime.UtcNow,
                CompanyId = dto.CompanyId,
                BranchId = dto.BranchId
            };

            await _repo.AddAsync(entity, cancellationToken);

            // ✅ Return clean response DTO
            return new ShiftChangeResponseDto
            {
                RequestId = entity.RequestId,
                UserId = entity.UserId,
                EmployeeName = entity.User?.UserName ?? "N/A",
                EmployeeCode = entity.User?.EmployeeCode ?? "N/A",
                ShiftDate = entity.ShiftDate,
                CurrentShiftName = entity.CurrentShift?.ShiftName ?? "N/A",
                RequestedShiftName = entity.RequestedShift?.ShiftName ?? "N/A",
                Reason = entity.Reason,
                Status = entity.Status,
                ResponseRemarks = entity.ResponseRemarks,
                ManagerName = entity.ManagerId?.ToString() ?? string.Empty,
                CreatedAt = (DateTime)entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        /// <summary>
        /// Approves a pending shift change request.
        /// </summary>
        public async Task ApproveShiftChangeAsync(
            int requestId,
            int currentUserId,
            string remarks,
            CancellationToken cancellationToken = default)
        {
            var request = await _repo.GetByIdAsync(requestId, cancellationToken)
                ?? throw new KeyNotFoundException("Shift change request not found.");

            if (!string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Request is not pending.");

            request.Status = "Approved";
            request.ResponseRemarks = remarks;
            request.UpdatedBy = currentUserId;
            request.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(request, cancellationToken);
        }

        /// <summary>
        /// Rejects a pending shift change request.
        /// </summary>
        public async Task RejectShiftChangeAsync(
            int requestId,
            int currentUserId,
            string remarks,
            CancellationToken cancellationToken = default)
        {
            var request = await _repo.GetByIdAsync(requestId, cancellationToken)
                ?? throw new KeyNotFoundException("Shift change request not found.");

            if (!string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Request is not pending.");

            request.Status = "Rejected";
            request.ResponseRemarks = remarks;
            request.UpdatedBy = currentUserId;
            request.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(request, cancellationToken);
        }

        /// <summary>
        /// Gets all shift change requests for the current logged-in user.
        /// </summary>
        public async Task<IEnumerable<ShiftChangeResponseDto>> GetUserRequestsAsync(
            int currentUserId,
            CancellationToken cancellationToken = default)
        {
            var requests = await _repo.GetRequestsByUserIdAsync(currentUserId, cancellationToken);

            return requests.Select(r => new ShiftChangeResponseDto
            {
                RequestId = r.RequestId,
                UserId = r.UserId,
                EmployeeName = r.User?.UserName ?? "N/A",
                EmployeeCode = r.User?.EmployeeCode ?? "N/A",
                ShiftDate = r.ShiftDate,
                CurrentShiftName = r.CurrentShift?.ShiftName ?? "N/A",
                RequestedShiftName = r.RequestedShift?.ShiftName ?? "N/A",
                Reason = r.Reason,
                Status = r.Status,
                ResponseRemarks = r.ResponseRemarks,
                ManagerName = r.ManagerId?.ToString() ?? string.Empty,
                CreatedAt = (DateTime)r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            });
        }

        /// <summary>
        /// Gets all pending shift change requests assigned to the logged-in manager.
        /// </summary>
        public async Task<IEnumerable<ShiftChangeResponseDto>> GetManagerPendingRequestsAsync(
            int currentUserId,
            CancellationToken cancellationToken = default)
        {
            var requests = await _repo.GetRequestsByManagerIdAsync(currentUserId, cancellationToken);

            return requests.Select(r => new ShiftChangeResponseDto
            {
                RequestId = r.RequestId,
                UserId = r.UserId,
                EmployeeName = r.User?.UserName ?? "N/A",
                EmployeeCode = r.User?.EmployeeCode ?? "N/A",
                ShiftDate = r.ShiftDate,
                CurrentShiftName = r.CurrentShift?.ShiftName ?? "N/A",
                RequestedShiftName = r.RequestedShift?.ShiftName ?? "N/A",
                Reason = r.Reason,
                Status = r.Status,
                ResponseRemarks = r.ResponseRemarks,
                ManagerName = r.ManagerId?.ToString() ?? string.Empty,
                CreatedAt = (DateTime)r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            });
        }
    }
}
