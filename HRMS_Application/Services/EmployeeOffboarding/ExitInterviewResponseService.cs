using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public sealed class ExitInterviewResponseService : IExitInterviewResponseService
    {
        private readonly IExitInterviewResponseRepository _repo;
        private readonly IOffboardingStatusRepository _offboardingStatusRepository;
        private readonly IOffboardStateService _offboardStateService;

        public ExitInterviewResponseService(IExitInterviewResponseRepository repo, IOffboardingStatusRepository offboardingStatusRepository, IOffboardStateService offboardStateService)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _offboardingStatusRepository = offboardingStatusRepository ?? throw new ArgumentNullException(nameof(offboardingStatusRepository));
            _offboardStateService = offboardStateService ?? throw new ArgumentNullException(nameof(offboardStateService));
        }

        public async Task<IEnumerable<ExitInterviewResponseDto>> GetByOffboardIdAsync(long offboardId)
        {
            if (offboardId <= 0)
            {
                AppLogger.Warn($"Invalid offboardId for exit interview responses. offboardId={offboardId}");
                throw new ArgumentException("Invalid request.", nameof(offboardId));
            }

            return await _repo.GetByOffboardIdAsync(offboardId);
        }

        public async Task<IEnumerable<ExitInterviewResponseDto>> GetByEmpIdAsync(int empId)
        {
            if (empId <= 0)
            {
                AppLogger.Warn($"Invalid empId for exit interview responses. empId={empId}");
                throw new ArgumentException("Invalid request.", nameof(empId));
            }

            return await _repo.GetByEmpIdAsync(empId);
        }

        public async Task<string> SaveAsync(SaveExitInterviewResponsesRequestDto request, int createdBy)
        {
            try
            {
                if (request == null)
                {
                    AppLogger.Warn("Save exit interview responses called with null request.");
                    throw new ArgumentNullException(nameof(request));
                }

                if (createdBy <= 0)
                {
                    AppLogger.Warn($"Invalid createdBy for exit interview responses. createdBy={createdBy}");
                    throw new ArgumentException("Invalid request.", nameof(createdBy));
                }

                if (request.OffboardId <= 0 || request.EmpId <= 0)
                {
                    AppLogger.Warn($"Invalid identifiers for exit interview responses. offboardId={request.OffboardId}, empId={request.EmpId}");
                    throw new ArgumentException("Invalid request.");
                }

                if (request.Responses == null || request.Responses.Count == 0)
                {
                    AppLogger.Warn($"No exit interview responses supplied. offboardId={request.OffboardId}, empId={request.EmpId}");
                    throw new ArgumentException("Invalid request.");
                }

                var existingForOffboard = (await _repo.GetByEmpIdAsync(request.EmpId))
                    .Where(r => r.OffboardId == request.OffboardId)
                    .Take(1)
                    .ToList();

                if (existingForOffboard.Count > 0)
                {
                    AppLogger.Warn($"Exit interview responses already submitted for this offboarding. offboardId={request.OffboardId}, empId={request.EmpId}");
                    throw new InvalidOperationException("Exit interview responses have already been submitted.");
                }

                // Normalize and validate content
                var normalized = request.Responses
                    .Where(r => r != null)
                    .Select(r => new ExitInterviewResponseDto
                    {
                        QuestionId = r.QuestionId,
                        AnswerText = string.IsNullOrWhiteSpace(r.AnswerText) ? null : r.AnswerText.Trim(),
                        AnswerRating = r.AnswerRating,
                        AnswerBoolean = r.AnswerBoolean,
                        OffboardId = request.OffboardId,
                        EmpId = request.EmpId
                    })
                    .Where(r => r.QuestionId > 0)
                    .GroupBy(r => r.QuestionId)
                    .Select(g => g.Last())
                    .ToList();

                if (normalized.Count == 0)
                {
                    AppLogger.Warn($"Exit interview responses invalid after normalization. offboardId={request.OffboardId}, empId={request.EmpId}");
                    throw new ArgumentException("Invalid request.");
                }

                AppLogger.Info($"Saving exit interview responses. offboardId={request.OffboardId}, empId={request.EmpId}, count={normalized.Count}");
                await _repo.SaveAsync(request.OffboardId, request.EmpId, normalized, createdBy);
                AppLogger.Info("Exit interview responses saved successfully.");
                var updated = await _offboardStateService.SetOffboardingStatusAsync(request.OffboardId, OffboardConstants.StateExitInterviewDone, createdBy, "Exit Interview Completed", "Employee completed exit interview");
                if (updated == null)
                    AppLogger.Warn($"Failed to update offboarding status to ExitInterviewDone. offboardId={request.OffboardId}");

                return "Exit Interview Response has been submitted successfully.";
            }
            catch (ArgumentNullException)
            {
                throw;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Unexpected error while saving exit interview responses. {ex}");
                throw new ApplicationException("Could not submit exit interview responses at this time.");
            }
        }
    }
}
