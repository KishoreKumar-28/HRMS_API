using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendanceLocationRepository
    {
        Task<IReadOnlyList<LocationOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<LocationOutDto?> GetAsync(int id, CancellationToken ct = default);
        Task<LocationOutDto> CreateAsync(LocationCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default);
        Task<LocationOutDto> UpdateAsync(int id, LocationUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default);
        Task SoftDeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default);
    }
}
