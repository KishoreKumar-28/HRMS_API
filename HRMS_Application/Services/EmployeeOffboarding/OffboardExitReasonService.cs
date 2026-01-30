using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <inheritdoc />
    /// <summary>
    /// Provides operations for managing offboard exit reasons.
    /// </summary>
    public class OffboardExitReasonService : IOffboardExitReasonService
    {
        private readonly IOffboardExitReasonRepository _repository;
        private readonly IOffboardExitTypeRepository _exitTypeRepository;
        private readonly ICompanyService _companyService;
        private readonly CurrentUserAccessor _user;

        public OffboardExitReasonService(
            IOffboardExitReasonRepository repository, 
            IOffboardExitTypeRepository exitTypeRepository,
            ICompanyService companyService, 
            CurrentUserAccessor currentUserAccessor)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _exitTypeRepository = exitTypeRepository ?? throw new ArgumentNullException(nameof(exitTypeRepository));
            _companyService = companyService ?? throw new ArgumentNullException(nameof(companyService));
            _user = currentUserAccessor ?? throw new ArgumentNullException(nameof(currentUserAccessor));
        }

        public async Task<OffboardExitReasonDto> CreateOffboardExitReasonAsync(OffboardExitReasonDto exitReasonDto)
        {
            AppLogger.Info($"CreateOffboardExitReasonAsync started for ExitReasonName: {exitReasonDto?.ExitReasonName}");
            try
            {
                ArgumentNullException.ThrowIfNull(exitReasonDto);
                if (string.IsNullOrWhiteSpace(exitReasonDto.ExitReasonName))
                    throw new ArgumentException("Exit reason name cannot be empty or whitespace.", nameof(exitReasonDto));
                if (exitReasonDto.ExitTypeId <= 0)
                    throw new ArgumentException("Valid exit type ID must be provided.", nameof(exitReasonDto));

                var userCompanyId = _user.CompanyId();

                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only create exit reasons for their own company
                    if (!exitReasonDto.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission denied. Cannot create global exit reason.");
                    if (exitReasonDto.CompanyId.HasValue && exitReasonDto.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission denied. Cannot create exit reason for another company.");

                    exitReasonDto.CompanyId = userCompanyId;
                }

                // Validate Company exists in the system
                var companyExists = await _companyService.GetCompanies(exitReasonDto.CompanyId) ?? throw new KeyNotFoundException("The specified company does not exist.");
                var company = companyExists.Items.FirstOrDefault(c => c.CompanyId == exitReasonDto.CompanyId) ?? null;
                if (company == null)
                    throw new KeyNotFoundException("The specified company does not exist.");

                // Validate Exit Type exists
                var exitType = await _exitTypeRepository.GetOffboardExitTypeAsync(exitReasonDto.ExitTypeId);
                if (exitType == null)
                    throw new KeyNotFoundException("The specified exit type does not exist.");

                // Validate exit type belongs to the same company
                if (exitType.CompanyId != exitReasonDto.CompanyId)
                    throw new ArgumentException("Exit type does not belong to the specified company.");

                var allExitReasonsCompany = await GetByCompanyIdAsync(company.CompanyId);
                bool isNameDuplicate = allExitReasonsCompany.Any(x => 
                    x.ExitTypeId == exitReasonDto.ExitTypeId && 
                    x.ExitReasonName.Equals(exitReasonDto.ExitReasonName, StringComparison.OrdinalIgnoreCase));
                if (isNameDuplicate)
                    throw new ArgumentException("Exit reason name already exists for this exit type.");

                exitReasonDto.IsActive = true;
                var created = await _repository.CreateOffboardExitReasonAsync(exitReasonDto);
                AppLogger.Info($"Offboard exit reason created: {created.ExitReasonName} (ID: {created.ExitReasonId})");
                return created;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in CreateOffboardExitReasonAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> DeleteOffboardExitReasonAsync(int exitReasonId, int deletedBy)
        {
            AppLogger.Info($"DeleteOffboardExitReasonAsync started for ExitReasonId: {exitReasonId}");
            try
            {
                if (exitReasonId <= 0)
                    throw new ArgumentException("Exit reason ID must be provided.", nameof(exitReasonId));

                // Check if exit reason exists
                var existingExitReason = await _repository.GetOffboardExitReasonAsync(exitReasonId) ?? throw new KeyNotFoundException("Exit reason not found.");

                var userCompanyId = _user.CompanyId();
                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only delete exit reasons for their own company
                    if (!existingExitReason.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission denied. Cannot delete global exit reason.");
                    if (existingExitReason.CompanyId.HasValue && existingExitReason.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission denied. Cannot delete exit reason for another company.");
                }

                bool isInUse = await _repository.IsOffboardExitReasonInUseAsync(exitReasonId);
                if (isInUse)
                    throw new InvalidOperationException("Cannot delete exit reason that is currently in use.");

                var result = await _repository.DeleteOffboardExitReasonAsync(exitReasonId, deletedBy);
                AppLogger.Info($"Offboard exit reason deleted: {exitReasonId}, Success: {result}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in DeleteOffboardExitReasonAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<OffboardExitReasonDto>> GetAllOffboardExitReasonsAsync()
        {
            AppLogger.Info($"GetAllOffboardExitReasonsAsync started");
            try
            {
                var all = await _repository.GetAllOffboardExitReasonsAsync();
                var result = all.Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt);
                AppLogger.Info($"GetAllOffboardExitReasonsAsync completed. Count: {result.Count()}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetAllOffboardExitReasonsAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<OffboardExitReasonDto> GetOffboardExitReasonAsync(int exitReasonId)
        {
            AppLogger.Info($"GetOffboardExitReasonAsync started for ExitReasonId: {exitReasonId}");
            try
            {
                if (exitReasonId <= 0)
                    throw new ArgumentException("Valid exit reason ID must be provided.", nameof(exitReasonId));
                var exitReason = await _repository.GetOffboardExitReasonAsync(exitReasonId);
                AppLogger.Info($"GetOffboardExitReasonAsync completed for ExitReasonId: {exitReasonId}");
                return exitReason;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetOffboardExitReasonAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<OffboardExitReasonDto> UpdateOffboardExitReasonAsync(OffboardExitReasonDto exitReasonDto)
        {
            AppLogger.Info($"UpdateOffboardExitReasonAsync started for ExitReasonId: {exitReasonDto?.ExitReasonId}");
            try
            {
                ArgumentNullException.ThrowIfNull(exitReasonDto);
                if (string.IsNullOrWhiteSpace(exitReasonDto.ExitReasonName))
                    throw new ArgumentException("Exit reason name cannot be empty or whitespace.", nameof(exitReasonDto));
                if (exitReasonDto.ExitTypeId <= 0)
                    throw new ArgumentException("Valid exit type ID must be provided.", nameof(exitReasonDto));

                // Check if exit reason exists
                var existingExitReason = await _repository.GetOffboardExitReasonAsync(exitReasonDto.ExitReasonId);
                if (existingExitReason == null)
                    throw new KeyNotFoundException("Exit reason not found.");

                var userCompanyId = _user.CompanyId();
                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only update exit reasons for their own company
                    if (!exitReasonDto.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission denied. Cannot update global exit reason.");
                    if (exitReasonDto.CompanyId.HasValue && exitReasonDto.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission denied. Cannot update exit reason for another company.");

                    exitReasonDto.CompanyId = userCompanyId;
                }

                var companyExists = await _companyService.GetCompanies(exitReasonDto.CompanyId) ?? throw new KeyNotFoundException("The specified company does not exist.");
                var company = companyExists.Items.FirstOrDefault(c => c.CompanyId == exitReasonDto.CompanyId) ?? null;
                if (company == null)
                    throw new KeyNotFoundException("The specified company does not exist.");

                // Validate Exit Type exists
                var exitType = await _exitTypeRepository.GetOffboardExitTypeAsync(exitReasonDto.ExitTypeId);
                if (exitType == null)
                    throw new KeyNotFoundException("The specified exit type does not exist.");

                // Validate exit type belongs to the same company
                if (exitType.CompanyId != exitReasonDto.CompanyId)
                    throw new ArgumentException("Exit type does not belong to the specified company.");

                var allExitReasonsCompany = await GetByCompanyIdAsync(company.CompanyId);
                bool isNameDuplicate = !string.Equals(existingExitReason.ExitReasonName, exitReasonDto.ExitReasonName, StringComparison.OrdinalIgnoreCase) &&
                    allExitReasonsCompany.Any(x => x.ExitReasonId != exitReasonDto.ExitReasonId && 
                        x.ExitTypeId == exitReasonDto.ExitTypeId &&
                        x.ExitReasonName.Equals(exitReasonDto.ExitReasonName, StringComparison.OrdinalIgnoreCase));
                if (isNameDuplicate)
                    throw new ArgumentException("Exit reason name already exists for this exit type.");

                var updated = await _repository.UpdateOffboardExitReasonAsync(exitReasonDto);
                AppLogger.Info($"Offboard exit reason updated: {updated.ExitReasonName} (ID: {updated.ExitReasonId})");
                return updated;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in UpdateOffboardExitReasonAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<OffboardExitReasonDto>> GetByCompanyIdAsync(Guid companyId)
        {
            AppLogger.Info($"GetByCompanyIdAsync started for CompanyId: {companyId}");
            try
            {
                var all = await _repository.GetAllOffboardExitReasonsAsync();
                var result = all.Where(x => x.IsActive && x.CompanyId == companyId).OrderByDescending(x => x.CreatedAt);
                AppLogger.Info($"GetByCompanyIdAsync completed for CompanyId: {companyId}. Count: {result.Count()}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetByCompanyIdAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<OffboardExitReasonDto>> GetByExitTypeIdAsync(int exitTypeId)
        {
            AppLogger.Info($"GetByExitTypeIdAsync started for ExitTypeId: {exitTypeId}");
            try
            {
                if (exitTypeId <= 0)
                    throw new ArgumentException("Valid exit type ID must be provided.", nameof(exitTypeId));

                var all = await _repository.GetByExitTypeIdAsync(exitTypeId);
                var result = all.Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt);
                AppLogger.Info($"GetByExitTypeIdAsync completed for ExitTypeId: {exitTypeId}. Count: {result.Count()}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetByExitTypeIdAsync: {ex.Message}", ex);
                throw;
            }
        }
    }
}
