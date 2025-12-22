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

        public OffboardService(IOffboardRepository repository, HRMSDbContext context, INoticePeriodService noticePeriodService, IOffboardApprovalService offboardApprovalService)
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

            if (existingOffboard.Any(o => o.OffboardingStatus != OffboardConstants.StateWithdrawn &&
                                          o.OffboardingStatus != OffboardConstants.StateRejected &&
                                          o.OffboardingStatus != OffboardConstants.StateCompleted))
            {
                // An active offboarding process exists
                throw new InvalidOperationException("An active resignation request is available");
            }

            // Get employee notice period 
            var noticePeriod = await _noticePeriodService.GetEmployeeNoticePeriodByEmpIdAsync(request.EmpId);
            if (noticePeriod.EmpNoticeId == 0)
            {
                throw new InvalidOperationException("Notice Period not available for employee type.");
            }

            // Calculate EmploymentEndDate based on NoticeDays
            var EmploymentEndDate = currentDate.AddDays(noticePeriod.NoticeDays);

            var offboard = new EmployeeOffboardDto
            {
                EmpId = request.EmpId,
                CompanyId = request.CompanyId,
                ResignationDate = currentDate,
                ReasonForResignation = request.ReasonForResignation,
                EmployeeRemarks = request.EmployeeRemarks,
                PersonalEmail = request.PersonalEmail,
                PersonalNumber = request.PersonalNumber,
                RequestedEndDate = null,
                NoticeDays = noticePeriod.NoticeDays,
                EmploymentEndDate = EmploymentEndDate,
                OffboardingStatus = OffboardConstants.StateInitiated,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            var createdRecord = await _repository.CreateEmployeeOffboardAsync(offboard);

            // Get Employee Reporting Manager Id
            var reportingManagerId = await _repository.GetEmployeeReportingManagerIdAsync(request.EmpId);

            // Get Employee HR ID
            var hrId = await _repository.GetEmployeeHrIdAsync(request.EmpId);

            // Validate that both reporting manager and HR are available
            if (!reportingManagerId.HasValue || !hrId.HasValue)
            {
                throw new InvalidOperationException("Employee must have a reporting manager and HR allocated to proceed with resignation.");
            }

            // Trigger offboard approval process
            await _offboardApprovalService.CreateApprovalWorkflowAsync(
                createdRecord.OffboardId, 
                reportingManagerId.Value, 
                hrId.Value, 
                createdBy);

            // TODO: Notify Reporting Manager, HR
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
                || employeeOffboard.OffboardingStatus != OffboardConstants.StateInitiated)
                return false;

            if (employeeOffboard.OffboardingStatus is OffboardConstants.StateInitiated
            or OffboardConstants.StateUnderApproval
            or OffboardConstants.StateInProgress)
            {
                employeeOffboard.OffboardingStatus = OffboardConstants.StateWithdrawn;
                employeeOffboard.EditedBy = empId;
                employeeOffboard.UpdatedAt = DateTime.UtcNow;

                await _repository.UpdateEmployeeOffboardAsync(employeeOffboard);

                return true;
            }

            return false;
        }

        public async Task<bool> SubmitExitInterviewAsync(long offboardId, string remarks, int hrUserId)
        {
            var offboard = await _repository.GetByIdAsync(offboardId);
            if (offboard == null) return false;

            if (offboard.OffboardId != 0 && offboard.OffboardingStatus != OffboardConstants.StateInProgress)
            {
                throw new InvalidOperationException($"Cannot submit exit interview for this offboarding because it is in {offboard.OffboardingStatus} state.");
            }

            if (offboard.OffboardingStatus == OffboardConstants.StateInProgress)
            {
                offboard.OffboardingStatus = OffboardConstants.StateCompleted;
                offboard.ExitInterviewRemarks = remarks;
                offboard.EditedBy = hrUserId;
                offboard.UpdatedAt = DateTime.UtcNow;

                await _repository.UpdateEmployeeOffboardAsync(offboard);
                
                return true;
            }

            return false;
        }

        public async Task<EmployeeOffboardDto?> UpdateOffboardingAsync(EmployeeOffboardDto offboardDto, int updatedBy)
        {
            offboardDto.EditedBy = updatedBy;
            var updatedOffboarding = await _repository.UpdateEmployeeOffboardAsync(offboardDto);

            return updatedOffboarding;
        }
    }
}
