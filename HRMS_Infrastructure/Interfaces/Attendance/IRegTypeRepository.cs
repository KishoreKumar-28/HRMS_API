using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IRegTypeRepository
    {
        Task<IReadOnlyList<RegTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<RegTypeOutDto?> GetAsync(int id, CancellationToken ct = default);
        Task<RegTypeOutDto> CreateAsync(RegTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default);
        Task<RegTypeOutDto> UpdateAsync(int id, RegTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default);
        Task SoftDeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default);
    }
}
