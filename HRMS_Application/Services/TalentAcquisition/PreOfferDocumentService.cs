//using HRMS_Application.Interfaces.TalentAcquisition;
//using HRMS_Domain.Models.DTOs.TalentAcquisition;
//using HRMS_Domain.Models.Entity;
//using HRMS_Domain.Utilities.Pagination;
//using HRMS_Infrastructure.Interfaces.TalentAcquisition;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace HRMS_Application.Services.TalentAcquisition
//{
//    public class EmployeePreOfferDocumentService : IEmployeePreOfferDocumentService
//    {
//        private readonly IEmployeePreOfferDocumentData _repo;
//        public EmployeePreOfferDocumentService(IEmployeePreOfferDocumentData repo)
//        {
//            _repo = repo;
//        }

//        public async Task<PagedResult<EmployeePreOfferDocumentDto>> GetCandidateDocumentsAsync(
//     int loggedInUserId,
//     int? employeeDocumentId = null,
//     int? candidateId = null,
//     int pageNo = 1,
//     int pageSize = 10,
//     CancellationToken ct = default)
//        {
           
//            var targetCandidateId = candidateId ?? loggedInUserId;

//            var (existingDocs, totalCount) = await _repo.GetDocumentsByCandidateAsync(
//                targetCandidateId, employeeDocumentId, pageNo, pageSize, ct);

//            var result = existingDocs.Select(d => new EmployeePreOfferDocumentDto
//            {
//                EmployeeDocumentId = d.EmployeeDocumentId,
//                DocumentTypeId = d.DocumentTypeId,
//                DocumentTypeName = d.DocumentType?.Name,
//                FilePath = d.FilePath,
//                ApproverStatusId = d.ApproverStatus ?? 0,
//                ApproverStatusName = d.ApproverStatusNavigation?.StatusAction ?? "Pending",
//                CreatedBy = d.CreatedBy,
//                EditedBy = d.EditedBy,
//                CreatedAt = d.CreatedAt,
//                EditedAt = d.EditedAt,
//                IsActive = d.IsActive
//            }).ToList();

//            return new PagedResult<EmployeePreOfferDocumentDto>
//            {
//                Items = result,
//                TotalCount = totalCount,
//                PageNo = pageNo,
//                PageSize = pageSize
//            };
//        }




//        public async Task<bool> CreateDocumentAsync(EmployeePreOfferInDocumentDto dto, int userId, CancellationToken ct = default)
//        {
//            var entity = new EmployeePreOfferDocument
//            {
               
//                DocumentTypeId = dto.DocumentTypeId,
//                FilePath = dto.FilePath,
//                CreatedBy = userId,
//                CreatedAt = DateTime.UtcNow,
//                IsActive = true
//            };

//            await _repo.AddAsync(entity, ct);
//            return true;
//        }

//        public async Task<bool> UpdateDocumentAsync(EmployeePreOfferUpdateDocumentDto dto, int userId, CancellationToken ct = default)
//        {
//            var entity = await _repo.GetDocumentByCandidateAndTypeAsync(dto.EmployeeDocumentId, dto.DocumentTypeId, ct);
//            if (entity == null) return false;

//            entity.FilePath = dto.FilePath;
//            entity.EditedBy = userId;
//            entity.EditedAt = DateTime.UtcNow;

//            await _repo.UpdateAsync(entity, ct);
//            return true;
//        }

//        public async Task<bool> DeleteDocumentAsync(int documentId, int userId, CancellationToken ct = default)
//        {
//            var entity = await _repo.GetDocumentByCandidateAndTypeAsync(documentId, documentId, ct);
//            if (entity == null) return false;

//            entity.IsActive = false;
//            entity.EditedBy = userId;
//            entity.EditedAt = DateTime.UtcNow;

//            await _repo.DeleteAsync(entity, ct);
//            return true;
//        }
//    }
//}
