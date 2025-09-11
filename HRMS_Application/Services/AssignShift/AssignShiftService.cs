using HRMS_Application.Interfaces.AssignShift;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AssignShift;

namespace HRMS_Application.Services.AssignShift
{
    public class AssignShiftService : IAssignShiftService
    {
        private readonly IAssignShiftRepo _repo;

        public AssignShiftService(IAssignShiftRepo repository)
        {
            _repo = repository;
        }

        public async Task AddAssignShift(AssignShiftDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.UserId <= 0)
                throw new ArgumentException("Invalid UserId.", nameof(dto.UserId));

            if (dto.ShiftId <= 0)
                throw new ArgumentException("Invalid ShiftId.", nameof(dto.ShiftId));

            if (dto.EffectiveFrom == dto.EffectiveTo)
                throw new ArgumentException("Effective From and Effective To cannot be the same.");

            if (dto.EffectiveTo < dto.EffectiveFrom)
                throw new ArgumentException("Effective To cannot be earlier than Effective From.");

            var existingShifts = await _repo.GetAssignShifts(null, cancellationToken);
            if (existingShifts.Any(s =>
                s.UserId == dto.UserId &&
                s.IsActive &&
                s.EffectiveFrom >= dto.EffectiveFrom &&
                s.EffectiveFrom <= dto.EffectiveTo))
            {
                throw new InvalidOperationException("User already has an active shift in this date range.");
            }
            await _repo.AddAssignShift(dto, userId, cancellationToken);
        }

        public async Task UpdateAssignShift(UpdateAssignShiftDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // Just call repo once (repo handles range logic)
            await _repo.UpdateAssignShift(dto, userId, cancellationToken);
        }





        public async Task<IEnumerable<AssignShiftDto>> GetAssignShifts(int? assignShiftId = null, CancellationToken cancellationToken = default)
        {

            return await _repo.GetAssignShifts(assignShiftId, cancellationToken);
        }

        public async Task DeleteAssignShift(int assignShiftId, int userId, CancellationToken cancellationToken = default)
        {
            if (assignShiftId <= 0)
            {
                throw new ArgumentException("Invalid AssignShiftId.", nameof(assignShiftId));
            }

            if (userId <= 0)
            {
                throw new ArgumentException("Invalid UserId.", nameof(userId));
            }

            await _repo.DeleteAssignShift(assignShiftId, userId, cancellationToken);
        }
    }
}
