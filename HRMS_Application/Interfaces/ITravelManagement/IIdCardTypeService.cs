using HRMS_Application.Models.DTOs.Master;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Master
{
    public interface IIdCardTypeService
    {
        Task<IEnumerable<IdCardTypeResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IdCardTypeResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(IdCardTypeRequestDto request, int userId, CancellationToken cancellationToken = default);
        Task UpdateAsync(int id, IdCardTypeRequestDto request, int userId, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
