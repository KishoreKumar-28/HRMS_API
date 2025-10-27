using HRMS_Application.Interfaces.Master;
using HRMS_Application.Models.DTOs.Master;
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Master;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Master
{
    public class IdCardTypeService : IIdCardTypeService
    {
        private readonly IIdCardTypeRepository _repository;
        private readonly HRMSDbContext _context;

        public IdCardTypeService(IIdCardTypeRepository repository, HRMSDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<IEnumerable<IdCardTypeResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _repository.GetAllAsync(cancellationToken);

            var userIds = entities.SelectMany(e => new[] { e.CreatedBy, e.UpdatedBy ?? 0 }).Distinct().ToList();
            var users = await _context.Users
                .Where(u => userIds.Contains(u.UserId))
                .Select(u => new { u.UserId, u.UserName })
                .ToDictionaryAsync(u => u.UserId, u => u.UserName, cancellationToken);

            return entities.Select(e => new IdCardTypeResponseDto
            {
                IdCardId = e.IdCardId,
                IdCardTypeName = e.IdCardTypeName,
                CreatedBy = e.CreatedBy,
                CreatedByName = users.ContainsKey(e.CreatedBy) ? users[e.CreatedBy] : "Unknown",
                CreatedAt = e.CreatedAt,
                UpdatedBy = e.UpdatedBy,
                UpdatedByName = e.UpdatedBy.HasValue && users.ContainsKey(e.UpdatedBy.Value)
                                ? users[e.UpdatedBy.Value]
                                : null,
                UpdatedAt = e.UpdatedAt
            });
        }

        public async Task<IdCardTypeResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return null;

            var createdByUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == entity.CreatedBy, cancellationToken);
            var updatedByUser = entity.UpdatedBy.HasValue
                ? await _context.Users.FirstOrDefaultAsync(u => u.UserId == entity.UpdatedBy.Value, cancellationToken)
                : null;

            return new IdCardTypeResponseDto
            {
                IdCardId = entity.IdCardId,
                IdCardTypeName = entity.IdCardTypeName,
                CreatedBy = entity.CreatedBy,
                CreatedByName = createdByUser?.UserName,
                CreatedAt = entity.CreatedAt,
                UpdatedBy = entity.UpdatedBy,
                UpdatedByName = updatedByUser?.UserName,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public async Task<int> CreateAsync(IdCardTypeRequestDto request, int userId, CancellationToken cancellationToken = default)
        {
            var entity = new IdCardTypeMaster
            {
                IdCardTypeName = request.IdCardTypeName,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            return await _repository.CreateAsync(entity, cancellationToken);
        }

        public async Task UpdateAsync(int id, IdCardTypeRequestDto request, int userId, CancellationToken cancellationToken = default)
        {
            var existing = await _repository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
                throw new KeyNotFoundException("IdCardType not found.");

            existing.IdCardTypeName = request.IdCardTypeName;
            existing.UpdatedBy = userId;
            existing.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(existing, cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _repository.DeleteAsync(id, cancellationToken);
        }
    }
}
