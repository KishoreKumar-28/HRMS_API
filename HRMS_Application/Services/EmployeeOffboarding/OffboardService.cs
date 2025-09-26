using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public class OffboardService : IOffboardService
    {
        private readonly IOffboardRepository _repository;
        private readonly INoticePeriodService _noticePeriodService;
        private readonly HRMSDbContext _context;
        private readonly IOffboardApprovalService _offboardApprovalService; 

        public OffboardService(IOffboardRepository repository, HRMSDbContext context,INoticePeriodService noticePeriodService, IOffboardApprovalService offboardApprovalService)
        {
            _repository = repository;
            _context = context;
            _noticePeriodService = noticePeriodService;
            _offboardApprovalService = offboardApprovalService;
        }

        public async Task<EmployeeOffboardDto?> InitiateResignationAsync(InitiateResignationRequestDto request, int createdBy)
        {
            // Get Current UTC DateTime and convert to Date only
            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

            // Check if an active offboarding process already exists for the employee
            var existingOffboard = await _repository.GetAllAsync(request.EmpId, null);

            if (existingOffboard.Any(o => o.OffboardingStatus != OffboardingStatesConstants.Withdrawn &&
                                          o.OffboardingStatus != OffboardingStatesConstants.Rejected &&
                                          o.OffboardingStatus != OffboardingStatesConstants.Completed))
            {
                // An active offboarding process exists
                throw new InvalidOperationException("An active resignation request is available");
            }

            // Get employee notice period 
            var noticePeriod = await _noticePeriodService.GetEmployeeNoticePeriodByEmpIdAsync(request.EmpId);
            if(noticePeriod.EmpNoticeId == 0)
            {
                throw new InvalidOperationException("Notice Period not available for employee type.");
            }

            // Calculate EmploymentEndDate based on NoticeDays
            var EmploymentEndDate = currentDate.AddDays(noticePeriod.NoticeDays);

            var offboard = new EmployeeOffboardDto
            {
                EmpId = request.EmpId,
                ResignationDate = currentDate,
                RequestedEndDate = null,
                NoticeDays = noticePeriod.NoticeDays,
                EmploymentEndDate = EmploymentEndDate,
                OffboardingStatus = OffboardingStatesConstants.Initiated,
                Remarks = request.Remarks,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

           var createdRecord =  await _repository.CreateEmployeeOffboardAsync(offboard);

            // TODO: Notify Reporting Manager, SkipLevel Manager, HR

            // Create a Approval Request to Reporting Manager
            await _offboardApprovalService.CreateApprovalAsync(createdRecord.OffboardId, createdBy, "Initiate Approval");

            return createdRecord;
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

                await _repository.UpdateEmployeeOffboardAsync(employeeOffboard);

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
                offboard.OffboardingStatus = request.Decision == OffboardingStatesConstants.Approved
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

                await _repository.UpdateEmployeeOffboardAsync(offboard);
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

                await _repository.UpdateEmployeeOffboardAsync(offboard);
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

            await _repository.UpdateEmployeeOffboardAsync(offboard);
            return true;
        }

        public async Task<bool> ForceCompleteAsync(long offboardId, int adminUserId)
        {
            var offboard = await _repository.GetByIdAsync(offboardId);
            if (offboard == null) return false;

            offboard.OffboardingStatus = OffboardingStatesConstants.Completed;
            offboard.EditedBy = adminUserId;
            offboard.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateEmployeeOffboardAsync(offboard);

            return true;
        }
    }
}
