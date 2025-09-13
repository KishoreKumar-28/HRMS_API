using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeReference;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeReferenceRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.EmployeeReferenceRepository
{
    public class EmployeeReferenceRepository : IEmployeeReferenceRepository
    {
        private readonly HRMSDbContext _context;

        public EmployeeReferenceRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);
            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }

            var reference = new HRMS_Domain.Models.Entity.EmployeeReference
            {
                UserId = userId,
                ReferrerName = dto.ReferrerName,
                CompanyCollegeName = dto.CompanyCollegeName,
                Designation = dto.Designation,
                Address = dto.Address,
                PhoneNo = dto.PhoneNo,
                StatusId = status.StatusId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            _context.EmployeeReferences.Add(reference);
            await _context.SaveChangesAsync(cancellationToken);

            var newValueJson = JsonSerializer.Serialize(reference);

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeReference,
                RecordId = reference.ReferenceId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "New Employee Reference Added",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            reference.ReasonId = reason.AuditId;
            _context.EmployeeReferences.Update(reference);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task UpdateEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var reference = await _context.EmployeeReferences
                .FirstOrDefaultAsync(r => r.ReferenceId == dto.ReferenceId && r.IsActive == true, cancellationToken);

            if (reference == null)
                throw new KeyNotFoundException("Employee reference not found.");

            if (reference.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only update your own employee references.");
            }

            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == "Pending" && s.IsActive == true, cancellationToken);

            var oldValue = JsonSerializer.Serialize(reference);

            reference.ReferrerName = dto.ReferrerName;
            reference.CompanyCollegeName = dto.CompanyCollegeName;
            reference.Designation = dto.Designation;
            reference.Address = dto.Address;
            reference.PhoneNo = dto.PhoneNo;
            reference.StatusId = status.StatusId;
            reference.EditedBy = userId;
            reference.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(reference);

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeReference,
                RecordId = reference.ReferenceId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Employee Reference Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            reference.ReasonId = reason.AuditId;
            _context.EmployeeReferences.Update(reference);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

        }

        public async Task<IEnumerable<EmployeeReferenceGetDto>> GetEmployeeReferences(int userId, int? referenceId = null, CancellationToken cancellationToken = default)
        {
            var query = from reference in _context.EmployeeReferences
                        join createdBy in _context.Users on reference.CreatedBy equals createdBy.UserId
                        join user in _context.Users on reference.UserId equals user.UserId
                        join status in _context.Statuses on reference.StatusId equals status.StatusId
                        join editedBy in _context.Users on reference.EditedBy equals editedBy.UserId into editedByGroup
                        from editedBy in editedByGroup.DefaultIfEmpty()

                        where reference.IsActive == true && reference.UserId == userId
                        select new EmployeeReferenceGetDto
                        {
                            ReferenceId = reference.ReferenceId,
                            ReferrerName = reference.ReferrerName,
                            CompanyCollegeName = reference.CompanyCollegeName,
                            Designation = reference.Designation,
                            Address = reference.Address,
                            PhoneNo = reference.PhoneNo,
                            StatusId = reference.StatusId,
                            StatusName = status.StatusAction,
                            IsActive = reference.IsActive,
                            CreatedAt = reference.CreatedAt,
                            EditedAt = reference.EditedAt,
                            CreatedByName = createdBy.UserName,
                            EditedByName = editedBy != null ? editedBy.UserName : null,
                            UserName = user.UserName
                        };
            if (referenceId.HasValue && referenceId.Value > 0)
            {
                query = query.Where(r => r.ReferenceId == referenceId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task DeleteEmployeeReference(int referenceId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var reference = await _context.EmployeeReferences
                .FirstOrDefaultAsync(r => r.ReferenceId == referenceId && r.IsActive == true, cancellationToken);

            if (reference == null)
            {
                throw new KeyNotFoundException("Employee reference not found.");
            }

            if (reference.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only delete your own employee references.");
            }

            var oldValue = JsonSerializer.Serialize(reference);

            reference.IsActive = false;
            reference.UserId = userId;
            reference.EditedBy = userId;
            reference.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(reference);

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeReference,
                RecordId = reference.ReferenceId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Employee Reference Deleted (Soft Delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            reference.ReasonId = reason.AuditId;
            _context.EmployeeReferences.Update(reference);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task UpdateEmployeeReferenceStatus(int referenceId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var reference = await _context.EmployeeReferences
                .FirstOrDefaultAsync(r => r.ReferenceId == referenceId && r.IsActive, cancellationToken);

            if (reference == null)
            {
                throw new KeyNotFoundException("Employee reference not found.");
            }
            if (statusId < 1 || statusId > 3)
            {
                throw new ArgumentException("Invalid status ID. Allowed values are: 1 (Pending), 2 (Approved), 3 (Rejected).");
            }

            if (reference.StatusId == 1 && (statusId == 2 || statusId == 3))
            {

            }
            else if (reference.StatusId == 3 && statusId == 2)
            {
          
            }
            else if (reference.StatusId == statusId)
            {
                throw new InvalidOperationException("The reference is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException($"Invalid status transition from {reference.StatusId} to {statusId}.");
            }
            var oldValue = JsonSerializer.Serialize(reference);

            reference.StatusId = statusId;
            reference.EditedBy = userId;
            reference.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(reference);

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeReference,
                RecordId = reference.ReferenceId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = statusId == 2 ? "Employee Reference Approved" :
                     statusId == 3 ? "Employee Reference Rejected" :
                     "Employee Reference Status Changed",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            reference.ReasonId = reason.AuditId;
            _context.EmployeeReferences.Update(reference);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task<IEnumerable<HRMS_Domain.Models.Entity.EmployeeReference>> GetEmployeeReferenceByStatus(int? referenceId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if (statusId < 1 || statusId > 3)
            {
                throw new ArgumentException("Invalid status ID. Allowed values are: 1 (Pending), 2 (Approved), 3 (Rejected).");
            }

            IQueryable<HRMS_Domain.Models.Entity.EmployeeReference> query = _context.EmployeeReferences
                .Where(r => r.IsActive && r.StatusId == statusId && r.UserId == userId);

            if (referenceId.HasValue && referenceId.Value > 0)
            {
                query = query.Where(r => r.ReferenceId == referenceId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }
    }
}
