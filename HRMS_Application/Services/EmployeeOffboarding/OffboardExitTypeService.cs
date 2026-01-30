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
    /// Provides operations for managing offboard exit types.
    /// </summary>
    public class OffboardExitTypeService : IOffboardExitTypeService
    {
        private readonly IOffboardExitTypeRepository _repository;
        private readonly ICompanyService _companyService;
        private readonly CurrentUserAccessor _user;

        public OffboardExitTypeService(IOffboardExitTypeRepository repository, ICompanyService companyService, CurrentUserAccessor currentUserAccessor)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _companyService = companyService ?? throw new ArgumentNullException(nameof(companyService));
            _user = currentUserAccessor ?? throw new ArgumentNullException(nameof(currentUserAccessor));
        }

        public async Task<OffboardExitTypeDto> CreateOffboardExitTypeAsync(OffboardExitTypeDto exitTypeDto)
        {
            AppLogger.Info($"CreateOffboardExitTypeAsync started for ExitTypeName: {exitTypeDto?.ExitTypeName}");
            try
            {
                ArgumentNullException.ThrowIfNull(exitTypeDto);
                if (string.IsNullOrWhiteSpace(exitTypeDto.ExitTypeName))
                    throw new ArgumentException("Exit type name cannot be empty or whitespace.", nameof(exitTypeDto));
                if (string.IsNullOrWhiteSpace(exitTypeDto.ShortCode))
                    throw new ArgumentException("Short code cannot be empty or whitespace.", nameof(exitTypeDto));

                var userCompanyId = _user.CompanyId();

                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only create exit types for their own company
                    if (!exitTypeDto.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission denied. Cannot create global exit type.");
                    if (exitTypeDto.CompanyId.HasValue && exitTypeDto.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission denied. Cannot create exit type for another company.");

                    exitTypeDto.CompanyId = userCompanyId;
                }

                // Validate Company exists in the system
                var companyExists = await _companyService.GetCompanies(exitTypeDto.CompanyId) ?? throw new KeyNotFoundException("The specified company does not exist.");
                var company = companyExists.Items.FirstOrDefault(c => c.CompanyId == exitTypeDto.CompanyId) ?? null;
                if (company == null)
                    throw new KeyNotFoundException("The specified company does not exist.");

                var allExitTypesCompany = await GetByCompanyIdAsync(company.CompanyId);
                bool isNameDuplicate = allExitTypesCompany.Any(x => x.ExitTypeName.Equals(exitTypeDto.ExitTypeName, StringComparison.OrdinalIgnoreCase));
                bool isCodeDuplicate = allExitTypesCompany.Any(x => x.ShortCode.Equals(exitTypeDto.ShortCode, StringComparison.OrdinalIgnoreCase));
                if (isNameDuplicate)
                    throw new ArgumentException("Exit type name already exists.");
                if (isCodeDuplicate)
                    throw new ArgumentException("Short code already exists.");

                exitTypeDto.IsActive = true;
                var created = await _repository.CreateOffboardExitTypeAsync(exitTypeDto);
                AppLogger.Info($"Offboard exit type created: {created.ExitTypeName} (ID: {created.ExitTypeId})");
                return created;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in CreateOffboardExitTypeAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> DeleteOffboardExitTypeAsync(int exitTypeId, int deletedBy)
        {
            AppLogger.Info($"DeleteOffboardExitTypeAsync started for ExitTypeId: {exitTypeId}");
            try
            {
                if (exitTypeId <= 0)
                    throw new ArgumentException("Exit type ID must be provided.", nameof(exitTypeId));

                // Check if exit type exists
                var existingExitType = await _repository.GetOffboardExitTypeAsync(exitTypeId) ?? throw new KeyNotFoundException("Exit type not found.");

                var userCompanyId = _user.CompanyId();
                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only delete exit types for their own company
                    if (!existingExitType.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission denied. Cannot delete global exit type.");
                    if (existingExitType.CompanyId.HasValue && existingExitType.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission denied. Cannot delete exit type for another company.");
                }

                bool isInUse = await _repository.IsOffboardExitTypeInUseAsync(exitTypeId);
                if (isInUse)
                    throw new InvalidOperationException("Cannot delete exit type that is currently in use.");

                var result = await _repository.DeleteOffboardExitTypeAsync(exitTypeId, deletedBy);
                AppLogger.Info($"Offboard exit type deleted: {exitTypeId}, Success: {result}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in DeleteOffboardExitTypeAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<OffboardExitTypeDto>> GetAllOffboardExitTypesAsync()
        {
            AppLogger.Info($"GetAllOffboardExitTypesAsync started");
            try
            {
                var all = await _repository.GetAllOffboardExitTypesAsync();
                var result = all.Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt);
                AppLogger.Info($"GetAllOffboardExitTypesAsync completed. Count: {result.Count()}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetAllOffboardExitTypesAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<OffboardExitTypeDto> GetOffboardExitTypeAsync(int exitTypeId)
        {
            AppLogger.Info($"GetOffboardExitTypeAsync started for ExitTypeId: {exitTypeId}");
            try
            {
                if (exitTypeId <= 0)
                    throw new ArgumentException("Valid exit type ID must be provided.", nameof(exitTypeId));
                var exitType = await _repository.GetOffboardExitTypeAsync(exitTypeId);
                AppLogger.Info($"GetOffboardExitTypeAsync completed for ExitTypeId: {exitTypeId}");
                return exitType;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetOffboardExitTypeAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<OffboardExitTypeDto> UpdateOffboardExitTypeAsync(OffboardExitTypeDto exitTypeDto)
        {
            AppLogger.Info($"UpdateOffboardExitTypeAsync started for ExitTypeId: {exitTypeDto?.ExitTypeId}");
            try
            {
                ArgumentNullException.ThrowIfNull(exitTypeDto);
                if (string.IsNullOrWhiteSpace(exitTypeDto.ExitTypeName))
                    throw new ArgumentException("Exit type name cannot be empty or whitespace.", nameof(exitTypeDto));
                if (string.IsNullOrWhiteSpace(exitTypeDto.ShortCode))
                    throw new ArgumentException("Short code cannot be empty or whitespace.", nameof(exitTypeDto));

                // Check if exit type exists
                var existingExitType = await _repository.GetOffboardExitTypeAsync(exitTypeDto.ExitTypeId);
                if (existingExitType == null)
                    throw new KeyNotFoundException("Exit type not found.");

                var userCompanyId = _user.CompanyId();
                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only update exit types for their own company
                    if (!exitTypeDto.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission denied. Cannot update global exit type.");
                    if (exitTypeDto.CompanyId.HasValue && exitTypeDto.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission denied. Cannot update exit type for another company.");

                    exitTypeDto.CompanyId = userCompanyId;
                }

                var companyExists = await _companyService.GetCompanies(exitTypeDto.CompanyId) ?? throw new KeyNotFoundException("The specified company does not exist.");
                var company = companyExists.Items.FirstOrDefault(c => c.CompanyId == exitTypeDto.CompanyId) ?? null;
                if (company == null)
                    throw new KeyNotFoundException("The specified company does not exist.");

                var allExitTypesCompany = await GetByCompanyIdAsync(company.CompanyId);
                bool isNameDuplicate = !string.Equals(existingExitType.ExitTypeName, exitTypeDto.ExitTypeName, StringComparison.OrdinalIgnoreCase) &&
                    allExitTypesCompany.Any(x => x.ExitTypeId != exitTypeDto.ExitTypeId && x.ExitTypeName.Equals(exitTypeDto.ExitTypeName, StringComparison.OrdinalIgnoreCase));
                bool isCodeDuplicate = !string.Equals(existingExitType.ShortCode, exitTypeDto.ShortCode, StringComparison.OrdinalIgnoreCase) &&
                    allExitTypesCompany.Any(x => x.ExitTypeId != exitTypeDto.ExitTypeId && x.ShortCode.Equals(exitTypeDto.ShortCode, StringComparison.OrdinalIgnoreCase));
                if (isNameDuplicate)
                    throw new ArgumentException("Exit type name already exists.");
                if (isCodeDuplicate)
                    throw new ArgumentException("Short code already exists.");

                var updated = await _repository.UpdateOffboardExitTypeAsync(exitTypeDto);
                AppLogger.Info($"Offboard exit type updated: {updated.ExitTypeName} (ID: {updated.ExitTypeId})");
                return updated;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in UpdateOffboardExitTypeAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<OffboardExitTypeDto>> GetByCompanyIdAsync(Guid companyId)
        {
            AppLogger.Info($"GetByCompanyIdAsync started for CompanyId: {companyId}");
            try
            {
                var all = await _repository.GetAllOffboardExitTypesAsync();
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

        public async Task<IEnumerable<OffboardExitTypeWithReasonsDto>> GetExitTypesWithReasonsAsync(Guid? companyId = null)
        {
            AppLogger.Info($"GetExitTypesWithReasonsAsync started for CompanyId: {companyId?.ToString() ?? "All"}");
            try
            {
                var result = await _repository.GetExitTypesWithReasonsAsync(companyId);
                AppLogger.Info($"GetExitTypesWithReasonsAsync completed. Count: {result.Count()}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetExitTypesWithReasonsAsync: {ex.Message}", ex);
                throw;
            }
        }
    }
}
