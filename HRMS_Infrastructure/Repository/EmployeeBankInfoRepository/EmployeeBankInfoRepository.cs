using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeBankInfoRepository;
using HRMS_Infrastructure.Interfaces.EmployeeReferenceRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.EmployeeBankInfoRepository
{
    public class EmployeeBankInfoRepository : IEmployeeBankInfoRepository
    {
        private readonly HRMSDbContext _context;

        public EmployeeBankInfoRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var status = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);

            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }

            var employeeBankInfo = new EmployeeBankInfo
            {
                UserId = userId,
                EffectiveDate = dto.EffectiveDate,
                PaymentTransaction = dto.PaymentTransaction,
                Ifsccode = dto.Ifsccode,
                BranchName = dto.BranchName,
                BankAccountName = dto.BankAccountName,
                BankAccountNo = dto.BankAccountNo,
                AccountName = dto.AccountName,
                AttachmentFilePath = dto.AttachmentFilePath,
                StatusId = status.StatusId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId,
                IsActive = true
            };

            _context.EmployeeBankInfos.Add(employeeBankInfo);
            await _context.SaveChangesAsync(cancellationToken);

            var newValueJson = JsonSerializer.Serialize(employeeBankInfo);

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeBankInfo,
                RecordId = employeeBankInfo.BankInfoId,
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "New Employee Bank Info Added",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };
            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            employeeBankInfo.ReasonId = reason.AuditId;
            _context.EmployeeBankInfos.Update(employeeBankInfo);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        
        public async Task UpdateEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var existingBankInfo = await _context.EmployeeBankInfos
                .FirstOrDefaultAsync(b => b.BankInfoId == dto.BankInfoId && b.IsActive == true, cancellationToken);

            var status = await _context.Statuses
                .FirstOrDefaultAsync(s => s.StatusAction == "Pending" && s.IsActive == true, cancellationToken);

            if (existingBankInfo == null)
            {
                throw new Exception("Existing Employee Bank Info not found.");
            }

            if (existingBankInfo.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only update your own Employee Bank Info.");
            }

            var oldValueJson = JsonSerializer.Serialize(existingBankInfo);

            existingBankInfo.EffectiveDate = dto.EffectiveDate;
            existingBankInfo.PaymentTransaction = dto.PaymentTransaction;
            existingBankInfo.Ifsccode = dto.Ifsccode;
            existingBankInfo.BranchName = dto.BranchName;
            existingBankInfo.BankAccountName = dto.BankAccountName;
            existingBankInfo.BankAccountNo = dto.BankAccountNo;
            existingBankInfo.AccountName = dto.AccountName;
            existingBankInfo.AttachmentFilePath = dto.AttachmentFilePath;
            existingBankInfo.StatusId = status.StatusId;
            existingBankInfo.EditedAt = DateTime.UtcNow;
            existingBankInfo.EditedBy = userId;

            _context.EmployeeBankInfos.Update(existingBankInfo);
            await _context.SaveChangesAsync(cancellationToken);

            var newValueJson = JsonSerializer.Serialize(existingBankInfo);

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeBankInfo,
                RecordId = existingBankInfo.BankInfoId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Employee Bank Info Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            existingBankInfo.ReasonId = reason.AuditId;
            _context.EmployeeBankInfos.Update(existingBankInfo);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<IEnumerable<EmployeeBankInfoGetDto>> GetEmployeeBankInfos(int userId, int? bankInfoId = null, CancellationToken cancellationToken = default)
        {
            var query = from bank in _context.EmployeeBankInfos
                        join createdBy in _context.Users on bank.CreatedBy equals createdBy.UserId
                        join user in _context.Users on bank.UserId equals user.UserId
                        join status in _context.Statuses on bank.StatusId equals status.StatusId
                        join editedBy in _context.Users on bank.EditedBy equals editedBy.UserId into editedByGroup
                        from editedBy in editedByGroup.DefaultIfEmpty()
                        join reason in _context.AuditLogs on bank.ReasonId equals reason.RecordId into reasonGroup
                        from reason in reasonGroup.DefaultIfEmpty()

                        where bank.IsActive == true && bank.UserId == userId
                        select new EmployeeBankInfoGetDto
                        {
                            BankInfoId = bank.BankInfoId,
                            UserId = bank.UserId,
                            EffectiveDate = bank.EffectiveDate,
                            PaymentTransaction = bank.PaymentTransaction,
                            Ifsccode = bank.Ifsccode,
                            BranchName = bank.BranchName,
                            BankAccountName = bank.BankAccountName,
                            BankAccountNo = bank.BankAccountNo,
                            AccountName = bank.AccountName,
                            AttachmentFilePath = bank.AttachmentFilePath,
                            StatusId = bank.StatusId,
                            StatusName = status.StatusAction,
                            CreatedAt = bank.CreatedAt,
                            EditedAt = bank.EditedAt,
                            CreatedByUserName = createdBy.UserName,
                            EditedByUserName = editedBy != null ? editedBy.UserName : null,
                            UserName = user.UserName,
                            ReasonText = reason != null ? reason.AuditInfo : null,
                            IsActive = bank.IsActive
                        };
            if (bankInfoId.HasValue && bankInfoId.Value > 0)
            {
                query = query.Where(b => b.BankInfoId == bankInfoId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task DeleteEmployeeBankInfo(int bankInfoId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var existingBankInfo = await _context.EmployeeBankInfos
                .FirstOrDefaultAsync(b => b.BankInfoId == bankInfoId && b.IsActive == true, cancellationToken);

            if (existingBankInfo == null)
            {
                throw new Exception("Employee Bank Info not found");
            }

            if (existingBankInfo.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only delete your own Bank Info.");
            }

            var oldValueJson = JsonSerializer.Serialize(existingBankInfo);

            existingBankInfo.IsActive = false;
            existingBankInfo.EditedBy = userId;
            existingBankInfo.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValueJson = JsonSerializer.Serialize(existingBankInfo);

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeBankInfo,
                RecordId = existingBankInfo.BankInfoId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Employee Bank Info Deleted",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);
            
            existingBankInfo.ReasonId = reason.AuditId;
            _context.EmployeeBankInfos.Update(existingBankInfo);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task UpdateEmployeeBankStatus(int bankInfoId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var employeeBank = await _context.EmployeeBankInfos
                .FirstOrDefaultAsync(b => b.BankInfoId == bankInfoId && b.IsActive == true, cancellationToken);

            if (employeeBank == null)
            {
                throw new Exception("Employee Bank record not found.");
            }

            var newStatus = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusId == statusId, cancellationToken);

            if (newStatus == null)
            {
                throw new ArgumentException($"Status ID '{statusId}' not found in the database.");
            }

            var pendingStatus = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);
            var approvedStatus = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Approved", cancellationToken);
            var rejectedStatus = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Rejected", cancellationToken);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
            {
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");
            }

            if (employeeBank.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {

            }
            else if (employeeBank.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {

            }
            else if (employeeBank.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The Employee Bank record is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {employeeBank.StatusId} to {newStatus.StatusId}.");
            }

            var oldValue = JsonSerializer.Serialize(employeeBank);

            employeeBank.StatusId = newStatus.StatusId;
            employeeBank.EditedBy = userId;
            employeeBank.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(employeeBank);

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeBankInfo,
                RecordId = employeeBank.BankInfoId,
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = $"{newStatus.StatusAction} Employee Bank Record",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };
            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);
            
            employeeBank.ReasonId = reason.AuditId;
            _context.EmployeeBankInfos.Update(employeeBank);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

        }

        // HR use
        public async Task<IEnumerable<EmployeeBankInfo>> GetEmployeeBanksByStatus(int? bankInfoId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses
                .FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive == true, cancellationToken);

            if (status == null)
            {
                throw new Exception("Status not found.");
            }

            if (status.StatusAction == "Pending")
            {                
            }
            else if (status.StatusAction == "Approved")
            {
            }
            else if (status.StatusAction == "Rejected")
            {
            }

            IQueryable<EmployeeBankInfo> query = _context.EmployeeBankInfos
                .Where(b => b.IsActive == true && b.StatusId == statusId);

            
            if (bankInfoId.HasValue && bankInfoId.Value > 0)
            {
                query = query.Where(b => b.BankInfoId == bankInfoId.Value);
            }

            return await query.ToListAsync(cancellationToken);

        }


    }
}
