using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public class EmployeeOffboardingService : IEmployeeOffboardingService
    {
        private readonly IEmployeeOffboardingRepository _repository;
        private readonly HRMSDbContext _context;
        public EmployeeOffboardingService(IEmployeeOffboardingRepository repository, HRMSDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<EmployeeOffboardDto?> InitiateResignationAsync(InitiateResignationRequestDto request)
        {
            var offboard = new EmployeeOffboardDto
            {
                EmpId = request.EmpId,
                ResignationDate = request.ResignationDate,
                RequestedEndDate = request.RequestedEndDate,
                NoticeDays = request.NoticeDays,
                EmploymentEndDate = request.RequestedEndDate ?? request.ResignationDate.AddDays(request.NoticeDays),
                OffboardingStatus = OffboardingStatesConstants.Initiated,
                Remarks = request.Remarks,
                CreatedBy = request.CreatedBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(offboard);
            await _repository.SaveChangesAsync();

            return new();
        }

        public async Task<IEnumerable<EmployeeOffboardDto>> GetOffboardingsAsync(int? empId, string? state)
        {
            var result = await _repository.GetAllAsync(empId, state);
            return result;
        }

        public async Task<EmployeeOffboardDto?> GetByIdAsync(long offboardId)
        {
            var employeeOffboard = await _repository.GetByIdAsync(offboardId);
            return employeeOffboard;
        }

        public async Task<bool> WithdrawResignationAsync(long offboardId, int empId)
        {
            var employeeOffboard = await _repository.GetByIdAsync(offboardId);
            if (employeeOffboard == null
                || employeeOffboard.EmpId != empId
                || employeeOffboard.OffboardingStatus != OffboardingStatesConstants.Initiated)
                return false;

            if (employeeOffboard.OffboardingStatus is OffboardingStatesConstants.Initiated
            or OffboardingStatesConstants.UnderApproval
            or OffboardingStatesConstants.InProgress)
            {

                employeeOffboard.OffboardingStatus = OffboardingStatesConstants.Withdrawn;
                employeeOffboard.UpdatedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(employeeOffboard);
                await _repository.SaveChangesAsync();

                return true;
            }

            return true;
        }

        public async Task<bool> ApproveAsync(long offboardId, ApprovalRequestDto request)
        {
            var offboard = await _repository.GetByIdAsync(offboardId);
            if (offboard == null) return false;

            if (offboard.OffboardingStatus == OffboardingStatesConstants.Initiated
            || offboard.OffboardingStatus == OffboardingStatesConstants.UnderApproval)
            {
                offboard.OffboardingStatus = request.IsApproved
                ? OffboardingStatesConstants.Approved
                : OffboardingStatesConstants.Rejected;

                offboard.Remarks = request.Remarks;
                offboard.UpdatedAt = DateTime.UtcNow;

                return true;
            }
            return false;
        }

        public async Task<bool> FinalizeAsync(long offboardId, int hrUserId)
        {
            var offboard = await _repository.GetByIdAsync(offboardId);
            if (offboard == null) return false;

            if (offboard.OffboardingStatus == OffboardingStatesConstants.Approved)
            {
                offboard.OffboardingStatus = OffboardingStatesConstants.InProgress;
                offboard.EditedBy = hrUserId;
                offboard.UpdatedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(offboard);
                await _repository.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<bool> SubmitExitInterviewAsync(long offboardId, string remarks, int hrUserId)
        {
            var offboard = await _repository.GetByIdAsync(offboardId);
            if (offboard == null) return false;

            if (offboard.OffboardingStatus == OffboardingStatesConstants.InProgress)
            {
                offboard.OffboardingStatus = OffboardingStatesConstants.Completed;
                offboard.ExitInterviewRemarks = remarks;
            offboard.EditedBy = hrUserId;
            offboard.UpdatedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(offboard);
                await _repository.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> SendRelievingLetterAsync(long offboardId, int hrUserId)
        {
            var offboard = await _repository.GetByIdAsync(offboardId);
            if (offboard == null) return false;

            if (offboard.OffboardingStatus != OffboardingStatesConstants.Completed)
                return false;

            offboard.RelievingLetterSentAt = DateTime.UtcNow;
            offboard.EditedBy = hrUserId;
            offboard.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(offboard);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ForceCompleteAsync(long offboardId, int adminUserId)
        {
            var offboard = await _repository.GetByIdAsync(offboardId);
            if (offboard == null) return false;

            offboard.OffboardingStatus = OffboardingStatesConstants.Completed;
            offboard.EditedBy = adminUserId;
            offboard.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(offboard);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}
