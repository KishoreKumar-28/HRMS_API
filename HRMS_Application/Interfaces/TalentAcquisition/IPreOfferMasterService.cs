using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    public interface IPreOfferMasterService
    {
        Task<PagedResult<PreofferTemplateDto>> GetPreofferTemplatesAsync(short? id, short? branchId, Guid companyId, int? pageNo = null, int? pageSize = null, CancellationToken ct = default);
        Task<PreofferTemplateDto> AddPreofferTemplateAsync(PreofferTemplateRequest request, int userId,  CancellationToken ct = default);
        Task<bool> UpdatePreofferTemplateAsync(short id, PreofferTemplateRequest request, int userId,CancellationToken ct = default);
        Task<bool> DeletePreofferTemplateAsync(short id, int userId, CancellationToken ct = default);
    }
}
