using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <summary>
    /// Service for managing employee offboarding processes including resignation initiation,
    /// withdrawal, exit interviews, and status management.
    /// </summary>
    /// <remarks>
    /// This service follows SOLID principles and provides atomic operations for offboarding workflows.
    /// All data modifications are performed through repository abstractions to maintain separation of concerns.
    /// </remarks>
    public class OffboardService : IOffboardService
    {
        private readonly IOffboardRepository _repository;
        private readonly INoticePeriodService _noticePeriodService;
        private readonly IOffboardApprovalService _offboardApprovalService;
        private readonly IOffboardingEmailService _offboardingEmailService;
        private readonly IUserManagementService _userManagementService;
        private readonly IEmployeeOffboardStateHistoryRepository _stateHistoryRepository;
        private readonly IOffboardStateService _offboardStateService;
        private readonly IEmployeeOffboardingClearanceService _clearanceService;
        private readonly IExitInterviewResponseService _exitInterviewResponseService;
        private readonly IOffboardExitTypeService _exitTypeService;
        private readonly IPersonalDataService _personalDataService;

        /// <summary>
        /// Initializes a new instance of the <see cref="OffboardService"/> class.
        /// </summary>
        /// <param name="repository">Repository for offboarding data operations.</param>
        /// <param name="noticePeriodService">Service for retrieving employee notice period information.</param>
        /// <param name="offboardApprovalService">Service for managing offboarding approval workflows.</param>
        /// <param name="userManagementService">Service for retrieving user/employee details.</param>
        /// <param name="stateHistoryRepository">Repository for offboarding state history.</param>
        public OffboardService(
            IOffboardRepository repository,
            INoticePeriodService noticePeriodService,
            IOffboardApprovalService offboardApprovalService,
            IOffboardingEmailService offboardingEmailService,
            IUserManagementService userManagementService,
            IEmployeeOffboardStateHistoryRepository stateHistoryRepository,
            IOffboardStateService offboardStateService,
            IEmployeeOffboardingClearanceService clearanceService,
            IExitInterviewResponseService exitInterviewResponseService,
            IOffboardExitTypeService exitTypeService,
            IPersonalDataService personalDataService)
        {
            _repository = repository;
            _noticePeriodService = noticePeriodService;
            _offboardApprovalService = offboardApprovalService;
            _offboardingEmailService = offboardingEmailService ?? throw new ArgumentNullException(nameof(offboardingEmailService));
            _userManagementService = userManagementService;
            _stateHistoryRepository = stateHistoryRepository;
            _offboardStateService = offboardStateService;
            _clearanceService = clearanceService;
            _exitInterviewResponseService = exitInterviewResponseService;
            _exitTypeService = exitTypeService;
            _personalDataService = personalDataService;
        }

        /// <summary>
        /// Initiates an employee resignation request with automatic approval workflow creation.
        /// </summary>
        /// <param name="request">The resignation initiation request containing employee and exit details.</param>
        /// <param name="createdBy">The user ID of the person initiating the resignation (typically the employee).</param>
        /// <returns>
        /// The created offboarding record with status 'UnderApproval', including populated navigation properties (EmpName, ExitTypeName, ExitReasonName, CompanyName).
        /// Returns null if creation fails.
        /// </returns>
        public async Task<EmployeeOffboardDto?> InitiateResignationAsync(InitiateResignationRequestDto request, int createdBy)
        {
            try
            {
                AppLogger.Info($"[InitiateResignationAsync] Started - EmpId: {request.EmpId}, CreatedBy: {createdBy}");

                var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

                // Validate business rules
                await ValidateNoActiveOffboardingExistsAsync(request.EmpId);
                var noticePeriod = await ValidateAndGetNoticePeriodAsync(request.EmpId);
                var reportingManagerId = await ValidateAndGetReportingManagerAsync(request.EmpId);
                // HR is optional; pass 0 to indicate no HR approver
                var hrId = 0;

                AppLogger.Info($"[InitiateResignationAsync] Validation completed - EmpId: {request.EmpId}, NoticeDays: {noticePeriod.NoticeDays}, ManagerId: {reportingManagerId}, HRId: {(hrId > 0 ? hrId.ToString() : "N/A")}");

                // Calculate employment end date
                var employmentEndDate = CalculateEmploymentEndDate(currentDate, noticePeriod.NoticeDays);

                // Build offboard DTO
                var offboard = BuildOffboardDto(request, createdBy, currentDate, noticePeriod.NoticeDays, employmentEndDate);

                AppLogger.Info($"[InitiateResignationAsync] Creating offboard and approvals atomically - EmpId: {request.EmpId}");

                // Create offboard and approvals atomically
                var createdRecord = await _repository.CreateOffboardWithApprovalsAtomicallyAsync(
                    offboard,
                    reportingManagerId,
                    null,
                    createdBy,
                    OffboardConstants.ApprovalTypeOffboard);

                AppLogger.Info($"[InitiateResignationAsync] Successfully created resignation - EmpId: {request.EmpId}, OffboardId: {createdRecord.OffboardId}, Status: {createdRecord.OffboardingStatus}");

                // Send resignation submitted emails to manager/HR and employee
                try
                {
                   await _offboardingEmailService.SendResignationSubmittedAsync(createdRecord.OffboardId, createdBy);
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[InitiateResignationAsync] Failed to send resignation submitted emails - OffboardId: {createdRecord.OffboardId}", ex);
                }

                // Send approval pending notification for manager and HR
                try
                {
                    // approvalType is Offboard for employee resignation
                    await _offboardingEmailService.SendApprovalRequestAsync(createdRecord.OffboardId, OffboardConstants.ApprovalTypeOffboard, createdBy);
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[InitiateResignationAsync] Failed to send approval request email - OffboardId: {createdRecord.OffboardId}", ex);
                }

                return createdRecord;
            }
            catch (InvalidOperationException ex)                                                                                                                                                
            {
                AppLogger.Error($"[InitiateResignationAsync] Business validation failed - EmpId: {request.EmpId}, Error: {ex.Message}", ex);
                throw; // Re-throw business validation exceptions as-is
            }
            catch (DbUpdateException ex)
            {
                AppLogger.Error($"[InitiateResignationAsync] Database update failed - EmpId: {request.EmpId}, InnerException: {ex.InnerException?.Message}", ex);
                throw new InvalidOperationException(
                    "Failed to create resignation request due to a database error. Please verify the data and try again. If the issue persists, contact support.", 
                    ex);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[InitiateResignationAsync] Unexpected error - EmpId: {request.EmpId}, ErrorType: {ex.GetType().Name}", ex);
                throw new InvalidOperationException(
                    "An unexpected error occurred while initiating your resignation. Please try again later. If the problem continues, contact support.", 
                    ex);
            }
        }

        /// <summary>
        /// Retrieves offboarding records based on optional filter criteria.
        /// </summary>
        /// <param name="empId">Optional employee ID to filter by. If null, returns all offboardings.</param>
        /// <param name="state">Optional offboarding status to filter by (e.g., 'Initiated', 'UnderApproval', 'Approved').</param>
        /// <returns>A collection of offboarding records matching the filter criteria, including navigation properties (EmpName, ExitTypeName, ExitReasonName, CompanyName).</returns>
        /// <remarks>
        /// <para>Filters can be combined or used independently:</para>
        /// <list type="bullet">
        /// <item><description>No filters: Returns all offboarding records</description></item>
        /// <item><description>Only empId: Returns all offboardings for that employee</description></item>
        /// <item><description>Only state: Returns all offboardings in that status</description></item>
        /// <item><description>Both: Returns offboardings for that employee in that status</description></item>
        /// </list>
        /// </remarks>
        public async Task<IEnumerable<EmployeeOffboardDto>> GetOffboardingsAsync(int? empId, string? state)
        {
            var result = await _repository.GetAllAsync(empId, state);
            return result;
        }

        /// <summary>
        /// Retrieves a specific offboarding record by its unique identifier.
        /// </summary>
        /// <param name="offboardId">The unique identifier of the offboarding record.</param>
        /// <returns>
        /// The offboarding record if found (including navigation properties: EmpName, ExitTypeName, ExitReasonName, CompanyName), or an empty DTO if not found.
        /// </returns>
        /// <remarks>
        /// Returns an empty DTO (default values) rather than null when the record is not found.
        /// Check the OffboardId property to determine if a valid record was returned.
        /// </remarks>
        public async Task<EmployeeOffboardDto?> GetByIdAsync(long offboardId)
        {
            var employeeOffboard = await _repository.GetByIdAsync(offboardId);
            return employeeOffboard;
        }

        /// <summary>
        /// Allows an employee to withdraw their resignation request.
        /// </summary>
        /// <param name="offboardId">The unique identifier of the offboarding record to withdraw.</param>
        /// <param name="empId">The employee ID attempting to withdraw the resignation.</param>
        /// <returns>
        /// <c>true</c> if the withdrawal was successful; <c>false</c> if the request could not be withdrawn.
        /// </returns>
        /// <remarks>
        /// <para>Withdrawal is only allowed under the following conditions:</para>
        /// <list type="bullet">
        /// <item><description>The offboarding record exists</description></item>
        /// <item><description>The requesting user is the employee who initiated the resignation</description></item>
        /// <item><description>The current status is 'Initiated', 'UnderApproval', or 'InProgress'</description></item>
        /// </list>
        /// <para>Note: There's a validation inconsistency in the code - the initial check requires 'Initiated' status,
        /// but the withdrawal logic allows 'Initiated', 'UnderApproval', or 'InProgress'. The first check should be removed
        /// or aligned with the second check.</para>
        /// <para>Upon successful withdrawal, the status is changed to 'Withdrawn' and audit fields are updated.</para>
        /// </remarks>
        public async Task<bool> RevokeResignationAsync(long offboardId, int empId, string? reason)
        {
            var employeeOffboard = await _repository.GetByIdAsync(offboardId);
            if (employeeOffboard == null || employeeOffboard.EmpId != empId)
                return false;

            // Only allow revoke in specific states
            if (employeeOffboard.OffboardingStatus is OffboardConstants.StateInitiated
                or OffboardConstants.StateApproved
                or OffboardConstants.StateClearanceDone
                or OffboardConstants.StateClearancePending)
            {
                var reportingManagerId = await ValidateAndGetReportingManagerAsync(empId);

                await _offboardApprovalService.CreateApprovalWorkflowAsync(
                    offboardId,
                    reportingManagerId,
                    null,
                    empId,
                    OffboardConstants.ApprovalTypeRevoke);

                try
                {
                    // Send revoke request email to manager and HR
                    await _offboardingEmailService.SendRevokeSubmittedAsync(offboardId, empId);

                    // Send approval request email for revoke
                    await _offboardingEmailService.SendApprovalRequestAsync(offboardId, OffboardConstants.ApprovalTypeRevoke, empId);
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[RevokeResignationAsync] Failed to send revoke approval request email - OffboardId: {offboardId}", ex);
                }

                return true;
            }
            else if (employeeOffboard.OffboardingStatus == OffboardConstants.StateExitInterviewPending)
            {
                throw new InvalidOperationException("Resignation cannot be revoked when Exit Interview is pending.");
            }
            else
            {
                throw new InvalidOperationException($"Resignation cannot be revoked in the current state: {employeeOffboard.OffboardingStatus}.");
            }
        }

        /// <summary>
        /// Updates an existing offboarding record with modified information.
        /// </summary>
        /// <param name="offboardDto">The offboarding DTO containing updated information.</param>
        /// <param name="updatedBy">The user ID performing the update.</param>
        /// <returns>The updated offboarding record.</returns>
        /// <remarks>
        /// <para>This method provides a general-purpose update mechanism for offboarding records.</para>
        /// <para>The EditedBy and UpdatedAt fields are automatically set before persistence.</para>
        /// <para>Consider adding validation to restrict which fields can be updated based on the current status,
        /// as some fields should only be modifiable in specific workflow states.</para>
        /// <para>The update operation is performed within a transaction and includes audit logging.</para>
        /// </remarks>
        public async Task<EmployeeOffboardDto?> UpdateOffboardingAsync(EmployeeOffboardDto offboardDto, int updatedBy)
        {
            offboardDto.EditedBy = updatedBy;

            // get existing to compare status
            var existing = await _repository.GetByIdAsync(offboardDto.OffboardId);
            var oldStatus = existing?.OffboardingStatus;

            var updatedOffboarding = await _repository.UpdateEmployeeOffboardAsync(offboardDto);

            try
            {
                var newStatus = updatedOffboarding?.OffboardingStatus;
                if (!string.Equals(oldStatus, newStatus, StringComparison.OrdinalIgnoreCase))
                {
                    await _offboardStateService.TryCreateHistoryAsync(offboardDto.OffboardId, oldStatus, newStatus, updatedBy, "Offboard Updated", $"Status changed from '{oldStatus}' to '{newStatus}'");
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[OFFBOARD][StateHistory] Failed to create history for UpdateOffboarding OffboardId={offboardDto.OffboardId}", ex);
            }

            return updatedOffboarding;
        }

        public async Task<EmployeeOffboardDto?> UpdateLastWorkingDayAsync(long offboardId, DateOnly employmentEndDate, int changedBy)
        {
            if (offboardId <= 0)
                throw new ArgumentException("Invalid offboardId.");

            var existing = await _repository.GetByIdAsync(offboardId);
            if (existing == null || existing.OffboardId == 0)
                return null;

            existing.EmploymentEndDate = employmentEndDate;
            existing.EmploymentEndDateChangedBy = changedBy;
            existing.EditedBy = changedBy;
            existing.UpdatedAt = DateTime.UtcNow;

            var updated = await _repository.UpdateEmployeeOffboardAsync(existing);
            return updated;
        }

        /// <summary>
        /// Gets offboarding info summary including employee details, reporting manager, relieving countdown, and clearance progress.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier.</param>
        /// <returns>Offboarding info summary.</returns>
        public async Task<OffboardingInfoDto?> GetOffboardingInfoAsync(long offboardId)
        {
            if (offboardId <= 0)
                return null;

            var offboard = await _repository.GetByIdAsync(offboardId);
            if (offboard == null || offboard.OffboardId == 0)
                return null;

            // Get employee details
            var employees = await _userManagementService.GetUserListAsync(userId: offboard.EmpId);
            var employee = employees?.FirstOrDefault();

            // Get reporting manager details if available
            string? reportingManagerName = null;
            string? reportingManagerDesignation = null;
            if (employee?.ReportingTo != null && employee.ReportingTo > 0)
            {
                var managers = await _userManagementService.GetUserListAsync(userId: employee.ReportingTo);
                var manager = managers?.FirstOrDefault();
                reportingManagerName = manager?.UserName;
                reportingManagerDesignation = manager?.Designation;
            }

            // Calculate tenure
            string? tenure = null;
            if (employee?.JoiningDate != null)
            {
                var joiningDate = employee.JoiningDate.Value;
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                var totalMonths = ((today.Year - joiningDate.Year) * 12) + today.Month - joiningDate.Month;
                if (today.Day < joiningDate.Day)
                    totalMonths--;

                var years = totalMonths / 12;
                var months = totalMonths % 12;
                tenure = years > 0
                    ? $"{years} year{(years > 1 ? "s" : "")} {months} month{(months != 1 ? "s" : "")}"
                    : $"{months} month{(months != 1 ? "s" : "")}";
            }

            // Calculate relieving days
            var relievingInDays = offboard.EmploymentEndDate.DayNumber - DateOnly.FromDateTime(DateTime.UtcNow).DayNumber;

            // Calculate completed steps based on status
            // 1 = Initiated, 2 = Approved, 3 = ExitInterviewDone, 4 = Completed
            var completedSteps = GetCompletedStepsFromStatus(offboard.OffboardingStatus);

            return new OffboardingInfoDto
            {
                OffboardId = offboard.OffboardId,
                EmpId = offboard.EmpId,
                EmployeeCode = employee?.EmployeeCode,
                EmployeeName = employee?.UserName ?? offboard.EmpName,
                DepartmentName = employee?.DepartmentName,
                DesignationName = employee?.Designation,
                Tenure = tenure,
                JoiningDate = employee?.JoiningDate,
                ReportingManagerId = employee?.ReportingTo,
                ReportingManagerName = reportingManagerName,
                ReportingManagerDesignation = reportingManagerDesignation,
                EmploymentEndDate = offboard.EmploymentEndDate,
                RelievingInDays = relievingInDays,
                OffboardingStatus = offboard.OffboardingStatus,
                CompletedSteps = completedSteps
            };
        }

        /// <summary>
        /// Gets the process timeline for an offboarding record showing all steps and their status.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier.</param>
        /// <returns>Timeline response with all process steps and their current status.</returns>
        public async Task<OffboardingTimelineResponse?> GetProcessTimelineAsync(long offboardId)
        {
            if (offboardId <= 0)
                return null;

            var offboard = await _repository.GetByIdAsync(offboardId);
            if (offboard == null || offboard.OffboardId == 0)
                return null;

            // Get state history for this offboarding (empty list if none found)
            var stateHistoryResult = await _stateHistoryRepository.GetByOffboardIdAsync(offboardId);
            var stateHistory = stateHistoryResult?.ToList() ?? [];

            // Define the standard workflow steps in order
            var workflowSteps = GetWorkflowSteps();

            // Determine current step index based on current status
            var currentStepIndex = GetStepIndex(offboard.OffboardingStatus);

            // Build timeline items
            var timelineItems = new List<OffboardingTimelineItemDto>();

            for (int i = 0; i < workflowSteps.Count; i++)
            {
                var step = workflowSteps[i];
                var historyRecord = stateHistory.FirstOrDefault(h => h.ToStatus == step.State);

                string uiStatus;
                if (offboard.OffboardingStatus == OffboardConstants.StateRevoked || 
                    offboard.OffboardingStatus == OffboardConstants.StateRejected)
                {
                    // For terminated flows, mark completed steps and the rest as pending
                    uiStatus = historyRecord != null ? TimelineUiStatus.Completed : TimelineUiStatus.Pending;
                }
                else if (i < currentStepIndex)
                {
                    uiStatus = TimelineUiStatus.Completed;
                }
                else if (i == currentStepIndex)
                {
                    uiStatus = TimelineUiStatus.Active;
                }
                else
                {
                    uiStatus = TimelineUiStatus.Pending;
                }

                timelineItems.Add(new OffboardingTimelineItemDto
                {
                    State = step.State,
                    Title = step.Title,
                    Description = historyRecord?.Description ?? step.DefaultDescription,
                    OccurredAt = historyRecord?.ChangedAt,
                    UiStatus = uiStatus
                });
            }

            // Add Revoked/Rejected step if applicable
            if (offboard.OffboardingStatus == OffboardConstants.StateRevoked)
            {
                var revokedHistory = stateHistory.FirstOrDefault(h => h.ToStatus == OffboardConstants.StateRevoked);
                timelineItems.Add(new OffboardingTimelineItemDto
                {
                    State = OffboardConstants.StateRevoked,
                    Title = "Resignation Revoked",
                    Description = revokedHistory?.Description ?? "The resignation request has been revoked by the employee.",
                    OccurredAt = revokedHistory?.ChangedAt,
                    UiStatus = TimelineUiStatus.Completed
                });
            }
            else if (offboard.OffboardingStatus == OffboardConstants.StateRejected)
            {
                var rejectedHistory = stateHistory.FirstOrDefault(h => h.ToStatus == OffboardConstants.StateRejected);
                timelineItems.Add(new OffboardingTimelineItemDto
                {
                    State = OffboardConstants.StateRejected,
                    Title = "Resignation Rejected",
                    Description = rejectedHistory?.Description ?? "The resignation request has been rejected.",
                    OccurredAt = rejectedHistory?.ChangedAt,
                    UiStatus = TimelineUiStatus.Completed
                });
            }

            return new OffboardingTimelineResponse
            {
                OffboardId = offboardId,
                CurrentState = offboard.OffboardingStatus ?? string.Empty,
                Items = timelineItems
            };
        }

        /// <summary>
        /// Asynchronously retrieves the resignation details associated with the specified offboarding identifier.
        /// </summary>
        /// <param name="offboardId">The unique identifier of the offboarding process for which to obtain resignation details.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a <see
        /// cref="ResignationDetailsDto"/> with the resignation details if found; otherwise, <see langword="null"/>.</returns>
        /// <exception cref="NotImplementedException">Thrown in all cases as the method is not yet implemented.</exception>
        public async Task<ResignationDetailsDto?> GetResignationDetailsAsync(long offboardId)
        {
            if (offboardId <= 0)
                return null;

            var offboard = await _repository.GetByIdAsync(offboardId);
            if (offboard == null || offboard.OffboardId == 0)
                return null;

            var approvals = (await _offboardApprovalService.GetApprovalsAsync(offboardId, new ApprovalsQuery()))?.ToList() ?? new List<OffboardApprovalDto>();
            var clearances = (await _clearanceService.GetByEmpIdAndOffboardIdAsync(offboard.EmpId, offboardId))?.ToList() ?? new List<EmployeeOffboardingClearanceDto>();
            var exitResponses = (await _exitInterviewResponseService.GetResponsesAsync(offboardId, null))?.ToList() ?? new List<ExitInterviewResponseDto>();

            return new ResignationDetailsDto
            {
                Offboard = offboard,
                Approvals = approvals,
                Clearances = clearances,
                ExitInterviewResponses = exitResponses
            };
        }

        /// <summary>
        /// Initiates a termination request for an employee (HR/Admin only).
        /// </summary>
        /// <param name="request">The termination initiation request containing employee and exit details.</param>
        /// <param name="createdBy">The user ID of the person initiating the termination (HR/Admin).</param>
        /// <returns>
        /// The created offboarding record with status 'Initiated', including populated navigation properties.
        /// Returns null if creation fails.
        /// </returns>
        public async Task<EmployeeOffboardDto?> InitiateTerminationAsync(InitiateTerminationRequestDto request, int createdBy)
        {
            try
            {
                AppLogger.Info($"[InitiateTerminationAsync] Started - EmpId: {request.EmpId}, CreatedBy: {createdBy}");

                // Validate business rules
                await ValidateNoActiveOffboardingExistsAsync(request.EmpId);

                // Validate ExitType is Termination
                var exitType = await _exitTypeService.GetOffboardExitTypeAsync(request.ExitTypeId);
                if (exitType == null || !exitType.ExitTypeName.Equals("Termination", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Selected Exit Type is not Termination.");

                // TODO: Validate Permission to Initiate Termination

                // Build offboard DTO
                var offboard = new EmployeeOffboardDto
                {
                    EmpId = request.EmpId,
                    CompanyId = exitType.CompanyId,
                    ResignationDate = request.EffectiveDate,
                    ExitTypeId = request.ExitTypeId,
                    ExitReasonId = request.ExitReasonId,
                    EmployeeRemarks = request.Remarks,
                    NoticeDays = 0,
                    EmploymentEndDate = request.EffectiveDate,
                    OffboardingStatus = OffboardConstants.StateInitiated,
                    IsActive = true,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow,
                    PersonalEmail = request.PersonalEmail,
                    PersonalNumber = request.PersonalNumber
                };

                AppLogger.Info($"[InitiateTerminationAsync] Creating offboard record for termination - EmpId: {request.EmpId}");

                // Create offboard record (no approval workflow for termination unless business requires)
                var createdRecord = await _repository.CreateEmployeeOffboardAsync(offboard);

                AppLogger.Info($"[InitiateTerminationAsync] Successfully created termination - EmpId: {request.EmpId}, OffboardId: {createdRecord.OffboardId}, Status: {createdRecord.OffboardingStatus}");

                // Audit log and state history
                try
                {
                    await _offboardStateService.TryCreateHistoryAsync(createdRecord?.OffboardId ?? 0, string.Empty, createdRecord?.OffboardingStatus, createdBy, "Termination Initiated", "Termination offboarding record created");
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[InitiateTerminationAsync] Failed to create history for OffboardId={createdRecord?.OffboardId}", ex);
                }

                // TODO: Send notification to employee and HR/Admin about termination

                return createdRecord;
            }
            catch (InvalidOperationException ex)
            {
                AppLogger.Error($"[InitiateTerminationAsync] Business validation failed - EmpId: {request.EmpId}, Error: {ex.Message}", ex);
                throw;
            }
            catch (DbUpdateException ex)
            {
                AppLogger.Error($"[InitiateTerminationAsync] Database update failed - EmpId: {request.EmpId}, InnerException: {ex.InnerException?.Message}", ex);
                throw new InvalidOperationException(
                    "Failed to create termination request due to a database error. Please verify the data and try again. If the issue persists, contact support.",
                    ex);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[InitiateTerminationAsync] Unexpected error - EmpId: {request.EmpId}, ErrorType: {ex.GetType().Name}", ex);
                throw new InvalidOperationException(
                    "An unexpected error occurred while initiating termination. Please try again later. If the problem continues, contact support.",
                    ex);
            }
        }

        /// <summary>
        /// Gets paginated offboarding history with advanced filters.
        /// </summary>
        public async Task<PagedResult<EmployeeOffboardDto>> GetOffboardingsHistoryAsync(EmployeeOffboardHistoryFilterDto filter)
        {
            var all = await _repository.GetAllAsync(filter.EmpId, filter.OffboardingStatus);
            var filtered = all.AsQueryable();

            // TeamId filter: get all employees in the team
            if (filter.TeamId.HasValue)
            {
                var teamUsers = await _userManagementService.GetUserListAsync(teamId: filter.TeamId);
                var teamUserIds = teamUsers.Select(u => u.UserId).ToHashSet();
                filtered = filtered.Where(x => teamUserIds.Contains(x.EmpId));
            }

            // ReportingManagerId filter: get all employees reporting to the manager
            if (filter.ReportingManagerId.HasValue)
            {
                var managerUsers = await _userManagementService.GetUserListAsync(reportingToId: filter.ReportingManagerId);
                var managerUserIds = managerUsers.Select(u => u.UserId).ToHashSet();
                filtered = filtered.Where(x => managerUserIds.Contains(x.EmpId));
            }

            if (filter.ExitTypeId.HasValue)
                filtered = filtered.Where(x => x.ExitTypeId == filter.ExitTypeId.Value);
            if (filter.CompanyId.HasValue)
                filtered = filtered.Where(x => x.CompanyId == filter.CompanyId);

            // SearchTerm filter
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLowerInvariant();
                filtered = filtered.Where(x =>
                    (!string.IsNullOrEmpty(x.EmpName) && x.EmpName.ToLowerInvariant().Contains(term))
                );
            }

            var totalCount = filtered.Count();
            var pageNo = filter.PageNo > 0 ? filter.PageNo : 1;
            var pageSize = filter.PageSize > 0 ? filter.PageSize : 20;
            var items = filtered.Skip((pageNo - 1) * pageSize).Take(pageSize).ToList();

            return new PagedResult<EmployeeOffboardDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Determines the number of completed progress steps based on offboarding status.
        /// </summary>
        /// <param name="status">The current offboarding status.</param>
        /// <returns>
        /// 0 for Withdrawn/Rejected (terminated flows),
        /// 1 for Initiated/UnderApproval,
        /// 2 for Approved/InProgress,
        /// 3 for ExitInterviewDone,
        /// 4 for Completed.
        /// </returns>
        private static int GetCompletedStepsFromStatus(string? status)
        {
            return status switch
            {
                OffboardConstants.StateInitiated => 1,
                OffboardConstants.StateApprovalInProgress => 1,
                OffboardConstants.StateApproved => 2,
                OffboardConstants.StateClearancePending => 2,
                OffboardConstants.StateExitInterviewDone => 3,
                OffboardConstants.StateCompleted => 4,
                OffboardConstants.StateRevoked => 0,
                OffboardConstants.StateRejected => 0,
                _ => 0
            };
        }

        /// <summary>
        /// Validates that no active offboarding process exists for the specified employee.
        /// </summary>
        /// <param name="empId">The employee ID to validate.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when an active resignation request (not Withdrawn, Rejected, or Completed) exists for the employee.
        /// </exception>
        /// <remarks>
        /// Active statuses that prevent new resignation initiation: Initiated, UnderApproval, Approved, InProgress.
        /// Inactive statuses that allow new resignation: Withdrawn, Rejected, Completed.
        /// </remarks>
        private async Task ValidateNoActiveOffboardingExistsAsync(int empId)
        {
            var existingOffboards = await _repository.GetAllAsync(empId, null);

            var hasActiveOffboarding = existingOffboards.Any(o =>
                o.OffboardingStatus != OffboardConstants.StateRevoked &&
                o.OffboardingStatus != OffboardConstants.StateRejected &&
                o.OffboardingStatus != OffboardConstants.StateCompleted &&
                o.OffboardingStatus != OffboardConstants.StateTerminated);

            if (hasActiveOffboarding)
            {
                throw new InvalidOperationException("An active resignation request is available");
            }
        }

        /// <summary>
        /// Retrieves and validates the notice period configuration for the specified employee.
        /// </summary>
        /// <param name="empId">The employee ID to retrieve notice period for.</param>
        /// <returns>The employee's notice period configuration containing notice days and other details.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when no notice period is configured for the employee's type.
        /// </exception>
        /// <remarks>
        /// Notice period is typically determined by the employee's designation, role, or employment type.
        /// The notice period configuration must exist before an employee can initiate resignation.
        /// </remarks>
        private async Task<dynamic> ValidateAndGetNoticePeriodAsync(int empId)
        {
            var noticePeriod = await _noticePeriodService.GetEmployeeNoticePeriodByEmpIdAsync(empId);

            if (noticePeriod.EmpNoticeId == 0)
            {
                throw new InvalidOperationException("Notice Period not available for employee type.");
            }

            return noticePeriod;
        }

        /// <summary>
        /// Retrieves and validates the reporting manager assignment for the specified employee.
        /// HR approval is optional.
        /// </summary>
        /// <param name="empId">The employee ID to retrieve approvers for.</param>
        /// <returns>
        /// The reporting manager ID who will approve the resignation.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the employee does not have a reporting manager allocated.
        /// </exception>
        /// <remarks>
        /// <para>The reporting manager must be allocated to the employee before resignation can be initiated.</para>
        /// <para>The reporting manager is retrieved from the employee's direct reporting structure.</para>
        /// <para>HR approval is optional and may be null.</para>
        /// </remarks>
        private async Task<int> ValidateAndGetApproversAsync(int empId)
        {
            var reportingManagerId = await _repository.GetEmployeeReportingManagerIdAsync(empId);

            if (!reportingManagerId.HasValue)
            {
                throw new InvalidOperationException(
                    "Employee must have a reporting manager allocated to proceed with resignation.");
            }

            return reportingManagerId.Value;
        }

        private async Task<int> ValidateAndGetReportingManagerAsync(int empId)
        {
            var reportingManagerId = await _repository.GetEmployeeReportingManagerIdAsync(empId);
            if (!reportingManagerId.HasValue)
            {
                throw new InvalidOperationException("Employee must have a reporting manager allocated to proceed with resignation.");
            }

            return reportingManagerId.Value;
        }

        /// <summary>
        /// Calculates the employment end date based on resignation date and notice period days.
        /// </summary>
        /// <param name="resignationDate">The date when resignation is submitted.</param>
        /// <param name="noticeDays">The number of notice period days configured for the employee.</param>
        /// <returns>The calculated employment end date (resignation date + notice days).</returns>
        /// <remarks>
        /// This is a pure function with no side effects, making it easily testable.
        /// The calculation is straightforward: resignation date + notice period days = employment end date.
        /// This date may be modified later during the approval process if notice is waived or adjusted.
        /// </remarks>
        private static DateOnly CalculateEmploymentEndDate(DateOnly resignationDate, int noticeDays)
        {
            return resignationDate.AddDays(noticeDays);
        }

        /// <summary>
        /// Builds an <see cref="EmployeeOffboardDto"/> object from the resignation request and calculated values.
        /// </summary>
        /// <param name="request">The resignation initiation request containing employee input.</param>
        /// <param name="createdBy">The user ID creating the offboard record.</param>
        /// <param name="resignationDate">The effective resignation date.</param>
        /// <param name="noticeDays">The number of notice period days.</param>
        /// <param name="employmentEndDate">The calculated employment end date.</param>
        /// <returns>A fully populated <see cref="EmployeeOffboardDto"/> ready for persistence.</returns>
        /// <remarks>
        /// <para>This is a pure function that performs mapping/transformation only.</para>
        /// <para>The offboard status is set to 'Initiated' initially but will be changed to 'UnderApproval' 
        /// during the atomic creation process.</para>
        /// <para>All audit fields (CreatedBy, CreatedAt) are set appropriately.</para>
        /// </remarks>
        private static EmployeeOffboardDto BuildOffboardDto(
            InitiateResignationRequestDto request,
            int createdBy,
            DateOnly resignationDate,
            int noticeDays,
            DateOnly employmentEndDate)
        {
            return new EmployeeOffboardDto
            {
                EmpId = request.EmpId,
                CompanyId = request.CompanyId,
                ResignationDate = resignationDate,
                ExitTypeId = request.ExitTypeId,
                ExitReasonId = request.ExitReasonId,
                EmployeeRemarks = request.EmployeeRemarks,
                PersonalEmail = request.PersonalEmail,
                PersonalNumber = request.PersonalNumber,
                RequestedEndDate = request.RequestedEndDate,
                NoticeDays = noticeDays,
                EmploymentEndDate = employmentEndDate,
                OffboardingStatus = OffboardConstants.StateInitiated,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Gets the ordered list of workflow steps for the offboarding process.
        /// </summary>
        private static List<(string State, string Title, string DefaultDescription)> GetWorkflowSteps()
        {
            return
            [
                (OffboardConstants.StateInitiated, "Resignation Initiated", "The resignation request has been submitted."),
                (OffboardConstants.StateApprovalInProgress, "Approval In Progress", "The resignation is pending approval from manager and HR."),
                (OffboardConstants.StateApproved, "Resignation Approved", "The resignation has been approved."),
                (OffboardConstants.StateClearancePending, "Clearance Pending", "Clearance process is in progress."),
                (OffboardConstants.StateClearanceDone, "Clearance Completed", "All clearances have been completed."),
                (OffboardConstants.StateExitInterviewPending, "Exit Interview Pending", "Exit interview is pending."),
                (OffboardConstants.StateExitInterviewDone, "Exit Interview Completed", "Exit interview has been completed."),
                (OffboardConstants.StateCompleted, "Offboarding Completed", "The offboarding process has been completed."),
                (OffboardConstants.StateRevoked, "Resignation Revoked", "The resignation request has been revoked."),
                (OffboardConstants.StateTerminated, "Terminated", "The employee has been terminated.")
            ];
        }

        /// <summary>
        /// Gets the step index for a given status in the workflow.
        /// </summary>
        private static int GetStepIndex(string? status)
        {
            return status switch
            {
                OffboardConstants.StateInitiated => 0,
                OffboardConstants.StateApprovalInProgress => 1,
                OffboardConstants.StateApproved => 2,
                OffboardConstants.StateClearancePending => 3,
                OffboardConstants.StateClearanceDone => 4,
                OffboardConstants.StateExitInterviewPending => 5,
                OffboardConstants.StateExitInterviewDone => 6,
                OffboardConstants.StateCompleted => 7,
                _ => -1
            };
        }

        /// <summary>
        /// Asynchronously retrieves a collection of employee offboarding records that represent termination events.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable collection of <see
        /// cref="EmployeeOffboardDto"/> objects for employees whose exit type is termination. If no termination records
        /// exist, the collection will be empty.</returns>
        public async Task<IEnumerable<EmployeeOffboardDto>> GetTerminationHistoryAsync()
        {
            // Use constant for Termination ExitTypeId
            var result = await _repository.GetAllAsync(null, null);
            return result.Where(x => x.ExitTypeId == OffboardConstants.ExitTypeIdTermination);
        }
    }
}
