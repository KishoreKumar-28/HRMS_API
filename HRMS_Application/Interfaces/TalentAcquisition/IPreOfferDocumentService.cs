//using HRMS_Domain.Models.DTOs.TalentAcquisition;
//using HRMS_Domain.Utilities.Pagination;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace HRMS_Application.Interfaces.TalentAcquisition
//{
//    public interface IEmployeePreOfferDocumentService
//    {
//        Task<PagedResult<EmployeePreOfferDocumentDto>> GetCandidateDocumentsAsync(
//      int loggedInUserId,
//      int? employeeDocumentId = null,
//      int? candidateId = null,
//      int pageNo = 1,
//      int pageSize = 10,
//      CancellationToken ct = default);
//        Task<bool> CreateDocumentAsync(EmployeePreOfferInDocumentDto dto, int userId, CancellationToken ct = default);
//        Task<bool> UpdateDocumentAsync(EmployeePreOfferUpdateDocumentDto dto, int userId, CancellationToken ct = default);
//        Task<bool> DeleteDocumentAsync(int documentId, int userId, CancellationToken ct = default);
//    }
//}
