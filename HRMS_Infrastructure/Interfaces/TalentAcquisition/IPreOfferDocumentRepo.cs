//using HRMS_Domain.Models.Entity;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
//{
//    public interface IEmployeePreOfferDocumentData
//    {
//        Task<(IEnumerable<EmployeePreOfferDocument> Documents, int TotalCount)> GetDocumentsByCandidateAsync(
//      int candidateId,
//      int? employeeDocumentId = null,
//      int pageNo = 1,
//      int pageSize = 10,
//      CancellationToken ct = default);
//        Task<EmployeePreOfferDocument?> GetDocumentByCandidateAndTypeAsync(
//      int employeeDocumentId,
//      int documentTypeId,
//      CancellationToken ct = default);
//        Task<EmployeePreOfferDocument> AddAsync(EmployeePreOfferDocument entity, CancellationToken ct = default);
//        Task UpdateAsync(EmployeePreOfferDocument entity, CancellationToken ct = default);
//        Task DeleteAsync(EmployeePreOfferDocument entity, CancellationToken ct = default);
//    }
//}
