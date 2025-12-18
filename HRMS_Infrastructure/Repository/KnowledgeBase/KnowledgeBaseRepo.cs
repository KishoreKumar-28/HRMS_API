using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.KnowledgeBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.KnowledgeBase
{
    public class KnowledgeBaseRepo:IKnowledgeBaseRepo
    {
        private readonly HRMSDbContext _context;
        public KnowledgeBaseRepo(HRMSDbContext context) 
        {
            _context = context;
        }

        public async Task<int> CreateKnowledgeBaseMasterAsync(KnowledgeBaseMaster entity, CancellationToken ct)
        {
            _context.KnowledgeBaseMasters.Add(entity);
            await _context.SaveChangesAsync(ct);
            return entity.Kbid;
        }

        Task<List<KnowledgeBaseMasterGridDto>> IKnowledgeBaseRepo.GetAllKnowledgeBaseMastersAsync()
        {
            throw new NotImplementedException();
        }

        Task<KnowledgeBaseMasterDto> IKnowledgeBaseRepo.GetKnowledgeBaseMasterByIdAsync(int kbId)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateKnowledgeBaseMasterAsync(KnowledgeBaseMaster entity, CancellationToken ct)
        {
            _context.KnowledgeBaseMasters.Update(entity);
            await _context.SaveChangesAsync(ct);
        }
    }
}
