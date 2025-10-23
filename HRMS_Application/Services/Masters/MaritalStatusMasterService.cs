using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Utilities.Data;
using HRMS_Infrastructure.Interfaces.Masters;

namespace HRMS_Application.Services.Masters
{
    /// <inheritdoc />
    public class MaritalStatusMasterService : IMaritalStatusMasterService
    {
        private readonly IMaritalStatusMasterRepository _maritalStatusRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="MaritalStatusMasterService"/> class.
        /// </summary>
        /// <param name="repository">Repository for marital status data access.</param>
        /// <exception cref="ArgumentNullException">Thrown when repository is null.</exception>
        public MaritalStatusMasterService(IMaritalStatusMasterRepository repository)
        {
            _maritalStatusRepository = repository ?? throw new ArgumentNullException(nameof(repository));
        }


        public async Task<MaritalStatusMasterDto> CreateMaritalStatusAsync(MaritalStatusMasterDto maritalStatusDto)
        {
            ArgumentNullException.ThrowIfNull(maritalStatusDto);

            DataHelper.SanitizeMaritalStatusDto(maritalStatusDto);

            var maritalStatuses = await _maritalStatusRepository.GetAllMaritalStatusesAsync();

            bool isNameDuplicate = maritalStatuses.Any(x => x.MaritalStatusName.Equals(maritalStatusDto.MaritalStatusName, StringComparison.OrdinalIgnoreCase));

            if (isNameDuplicate)
                throw new ArgumentException("Marital status name already exists.");

            maritalStatusDto.IsActive = true;

            var createdEntity = await _maritalStatusRepository.CreateMaritalStatusAsync(maritalStatusDto);

            return createdEntity;
        }

        public async Task<bool> DeleteMaritalStatusAsync(int maritalStatusId, int deletedBy)
        {
            if (maritalStatusId <= 0)
                throw new ArgumentException("Marital status ID must be provided.", nameof(maritalStatusId));

            // TODO: Check if marital status is in use
            bool isInUse = false;

            if (isInUse)
                throw new InvalidOperationException("Cannot delete marital status that is currently in use.");

            return await _maritalStatusRepository.DeleteMaritalStatusAsync(maritalStatusId, deletedBy);
        }

        public async Task<IEnumerable<MaritalStatusMasterDto>> GetAllMaritalStatusesAsync()
        {
            var all = await _maritalStatusRepository.GetAllMaritalStatusesAsync();
            return all.Where(x => x.IsActive).OrderBy(x => x.MaritalStatusName);
        }

        public async Task<MaritalStatusMasterDto> GetMaritalStatusByIdAsync(int? maritalStatusId = null)
        {
            if (!maritalStatusId.HasValue)
                throw new ArgumentException("Marital status ID must be provided.", nameof(maritalStatusId));

            var maritalStatus = await _maritalStatusRepository.GetMaritalStatusAsync(maritalStatusId.Value);
            return maritalStatus;
        }

        public async Task<MaritalStatusMasterDto> UpdateMaritalStatusAsync(MaritalStatusMasterDto maritalStatusDto)
        {
            ArgumentNullException.ThrowIfNull(maritalStatusDto);

            DataHelper.SanitizeMaritalStatusDto(maritalStatusDto);

            var maritalStatuses = await _maritalStatusRepository.GetAllMaritalStatusesAsync();

            // Get existing marital status
            var existingMaritalStatus = await _maritalStatusRepository.GetMaritalStatusAsync(maritalStatusDto.MaritalStatusId);
            if (existingMaritalStatus == null)
                throw new ArgumentException($"Marital status with ID {maritalStatusDto.MaritalStatusId} not found.");

            // Only check for duplicates if the value has changed
            bool isNameDuplicate = !string.Equals(existingMaritalStatus.MaritalStatusName, maritalStatusDto.MaritalStatusName, StringComparison.OrdinalIgnoreCase) &&
                                  maritalStatuses.Any(x => x.MaritalStatusId != maritalStatusDto.MaritalStatusId &&
                                             string.Equals(x.MaritalStatusName, maritalStatusDto.MaritalStatusName, StringComparison.OrdinalIgnoreCase));

            if (isNameDuplicate)
                throw new ArgumentException("Marital status name already exists.");

            var updatedEntity = await _maritalStatusRepository.UpdateMaritalStatusAsync(maritalStatusDto);

            return updatedEntity;
        }
    }
}
