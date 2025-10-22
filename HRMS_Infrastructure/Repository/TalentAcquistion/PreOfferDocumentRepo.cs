//using HRMS_Domain.Context;
//using HRMS_Domain.Models.Entity;
//using HRMS_Infrastructure.Interfaces.TalentAcquisition;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;

//namespace HRMS_Infrastructure.Repository.TalentAcquistion
//{
//    public class IdentificationDetailsRepository : IEmployeePreOfferDocumentData
//    {
//        private readonly HRMSDbContext _context;
//        public IdentificationDetailsRepository(HRMSDbContext context)
//        {
//            _context = context;
//        }

//        public async Task<(IEnumerable<EmployeePreOfferDocument> Documents, int TotalCount)> GetDocumentsByCandidateAsync(
//     int candidateId,
//     int? employeeDocumentId = null,
//     int pageNo = 1,
//     int pageSize = 10,
//     CancellationToken ct = default)
//        {
//            var query = _context.EmployeePreOfferDocuments
//                .AsNoTracking()
//                .Include(d => d.DocumentType)
//                .Include(d => d.ApproverStatusNavigation)
//                .Where(d => d.CreatedBy == candidateId && d.IsActive == true);

//            if (employeeDocumentId.HasValue && employeeDocumentId > 0)
//            {
//                query = query.Where(d => d.EmployeeDocumentId == employeeDocumentId.Value);
//            }

//            var totalCount = await query.CountAsync(ct);

//            var documents = await query
//                .OrderBy(d => d.EmployeeDocumentId)
//                .Skip((pageNo - 1) * pageSize)
//                .Take(pageSize)
//                .ToListAsync(ct);

//            return (documents, totalCount);
//        }

//        public async Task<EmployeePreOfferDocument?> GetDocumentByCandidateAndTypeAsync(
//    int employeeDocumentId,
//    int documentTypeId,
//    CancellationToken ct = default)
//        {
//            return await _context.EmployeePreOfferDocuments
//                .FirstOrDefaultAsync(d => d.EmployeeDocumentId == employeeDocumentId
//                                          && d.DocumentTypeId == documentTypeId
//                                          && d.IsActive == true, ct);
//        }


//        public async Task<EmployeePreOfferDocument> AddAsync(EmployeePreOfferDocument entity, CancellationToken ct = default)
//        {
//            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct);
//            if (status == null)
//            {
//                throw new Exception("Active status not found in the database.");
//            }

//            entity.ApproverStatus = status.StatusId;
//            _context.EmployeePreOfferDocuments.Add(entity);
//            await _context.SaveChangesAsync(ct);
//            return entity;
//        }

//        public async Task UpdateAsync(EmployeePreOfferDocument entity, CancellationToken ct = default)
//        {
//            _context.EmployeePreOfferDocuments.Update(entity);
//            await _context.SaveChangesAsync(ct);
//        }

//        public async Task DeleteAsync(EmployeePreOfferDocument entity, CancellationToken ct = default)
//        {
//            entity.IsActive = false;
//            _context.EmployeePreOfferDocuments.Update(entity);
//            await _context.SaveChangesAsync(ct);
//        }
//    }
//}
