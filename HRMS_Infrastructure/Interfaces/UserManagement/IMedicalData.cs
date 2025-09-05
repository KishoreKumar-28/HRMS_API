using HRMS_Domain.Models.DTOs.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IMedicalData
    {
        Task<IEnumerable<MedicalDataDto>> GetMedicalDataListAsync(
            int? userId = null,
            int? medicalId = null,
            bool? isActive = null,
            CancellationToken ct = default);

        Task<bool> CreateMedicalDataAsync(MedicalDatumInDto dto, CancellationToken ct = default);

        Task<bool> UpdateMedicalDataAsync(MedicalDatumInDto dto, CancellationToken ct = default);

        Task<bool> DeleteMedicalDataAsync(int medicalId, int deletedBy, string reasonText, CancellationToken ct = default);
    }

}
