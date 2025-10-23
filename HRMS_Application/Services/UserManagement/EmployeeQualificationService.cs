using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class EmployeeQualificationService : IEmployeeQualificationService
    {
        private readonly IEmployeeQualificationData _repo;
        private readonly HRMSDbContext _context;
        private readonly IAuditRepository _auditRepository;
        private readonly IStatusRepository _statusRepository;
        private readonly IMasterRepo _masterRepo;
        public EmployeeQualificationService(IEmployeeQualificationData employeeQualificationRepo, HRMSDbContext hRMSDbContext, IAuditRepository auditRepository,IStatusRepository statusRepository, IMasterRepo masterRepo)
        {
            _repo = employeeQualificationRepo;
            _context = hRMSDbContext;
            _auditRepository = auditRepository;
            _statusRepository = statusRepository;
            _masterRepo = masterRepo;
        }

        public async Task<PagedResult<EmployeeQualificationDto>> GetEmployeeQualificationsAsync(
     int loggedInUserId,
     int? userId = null,
     int? qualificationId = null,
     bool? isActive = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     Guid? companyId = null,
     short? branchId = null,
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching EmployeeQualifications. LoggedInUserId={loggedInUserId}, " +
                            $"UserId={userId}, CompanyId={companyId}, BranchId={branchId}, QualificationId={qualificationId}, " +
                            $"IsActive={isActive}, SearchText={searchText}, PageNo={pageNo}, PageSize={pageSize}");

            var (entities, totalCount) = await _repo.GetAsync(
                userId, isActive, pageNo, pageSize, companyId, branchId, ct);

            if (userId.HasValue)
            {
                entities = entities.Where(q => q.UserId == userId.Value).ToList();
                totalCount = entities.Count();
            }
            else
            {
                entities = entities.Where(q => q.UserId == loggedInUserId || q.UserId != 0).ToList();
                totalCount = entities.Count();
            }

            if (qualificationId.HasValue)
            {
                entities = entities.Where(q => q.QualificationId == qualificationId.Value).ToList();
                totalCount = entities.Count();
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lowerSearch = searchText.Trim().ToLower();
                entities = entities.Where(q =>
                    (q.Qualification != null && q.Qualification.ToLower().Contains(lowerSearch)) ||
                    (q.Specialization != null && q.Specialization.ToLower().Contains(lowerSearch)) ||
                    (q.University != null && q.University.ToLower().Contains(lowerSearch)) ||
                    (q.Institute != null && q.Institute.ToLower().Contains(lowerSearch)) ||
                    (q.CreatedByNavigation?.UserName != null && q.CreatedByNavigation.UserName.ToLower().Contains(lowerSearch)) ||
                    (q.EditedByNavigation?.UserName != null && q.EditedByNavigation.UserName.ToLower().Contains(lowerSearch))
                ).ToList();
                totalCount = entities.Count();
            }

            var result = entities.Select(q => new EmployeeQualificationDto
            {
                QualificationId = q.QualificationId,
                UserId = q.UserId,
                Qualification = q.Qualification,
                Specialization = q.Specialization,
                University = q.University,
                Institute = q.Institute,
                MediumOfInstruction = q.MediumOfInstruction,
                YearOfPassing = q.YearOfPassing,
                CourseType = q.CourseType,
                StatusId = q.StatusId,
                StatusName = q.Status?.StatusAction,
                CourseAppraisal = q.CourseAppraisal,
                IsActive = q.IsActive,
                CreatedBy = q.CreatedBy,
                CreatedByName = q.CreatedByNavigation?.UserName,
                EditedBy = q.EditedBy,
                EditedByName = q.EditedByNavigation?.UserName,
                CreatedAt = q.CreatedAt,
                EditedAt = q.EditedAt,
                ReasonId = q.ReasonId
            });

            AppLogger.Debug($"[Service] Retrieved {result.Count()} employee qualifications. TotalCount={totalCount}");

            return new PagedResult<EmployeeQualificationDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }



        public async Task<bool> CreateEmployeeQualificationAsync(EmployeeQualificationInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
           
           
            var targetUserId = dto.UserId ?? loggedInUserId;

            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                         ?? throw new Exception("Pending status not found.");

            var entity = new EmployeeQualification
            {
                UserId = targetUserId,
                Qualification = dto.Qualification,
                Specialization = dto.Specialization,
                University = dto.University,
                Institute = dto.Institute,
                MediumOfInstruction = dto.MediumOfInstruction,
                YearOfPassing = dto.YearOfPassing,
                CourseType = dto.CourseType,
                CourseAppraisal = dto.CourseAppraisal,
                StatusId = status.StatusId,
                IsActive = true,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(entity, ct);

            var auditData = new
            {
                entity.QualificationId,
                entity.UserId,
                entity.Qualification,
                entity.Specialization,
                entity.University,
                entity.Institute,
                entity.MediumOfInstruction,
                entity.YearOfPassing,
                entity.CourseType,
                entity.CourseAppraisal,
                entity.StatusId,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt
            };

            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeQualification),
                entity.QualificationId.ToString(),
                oldValue: null,
                newValue: auditData,
                reasonText: "Created new employee qualification",
                loggedInUserId,
                ct
            );

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }


        public async Task<bool> UpdateEmployeeQualificationAsync(
     EmployeeQualificationUpdateDto dto,
     int userId,
     CancellationToken ct = default)
        {
            // 1️⃣ Fetch existing entity
            var entity = await _repo.GetByIdAsync(dto.QualificationId, ct)
                ?? throw new KeyNotFoundException($"Qualification {dto.QualificationId} not found.");

            // 2️⃣ Take a snapshot for audit logging (without navigation properties)
            var oldSnapshot = new
            {
                entity.QualificationId,
                entity.Qualification,
                entity.Specialization,
                entity.University,
                entity.Institute,
                entity.MediumOfInstruction,
                entity.YearOfPassing,
                entity.CourseType,
                entity.CourseAppraisal,
                entity.StatusId,
                entity.ReasonId,
                entity.EditedBy,
                entity.EditedAt
            };

            // 3️⃣ Update entity fields
            entity.Qualification = dto.Qualification;
            entity.Specialization = dto.Specialization;
            entity.University = dto.University;
            entity.Institute = dto.Institute;
            entity.MediumOfInstruction = dto.MediumOfInstruction;
            entity.YearOfPassing = dto.YearOfPassing;
            entity.CourseType = dto.CourseType;
            entity.CourseAppraisal = dto.CourseAppraisal;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            // 4️⃣ Set status to Pending
            var pendingStatus = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                ?? throw new Exception("Pending status not found.");

            entity.StatusId = pendingStatus.StatusId;

            // 5️⃣ Save updated entity
            await _repo.UpdateAsync(entity, ct);

            // 6️⃣ Log audit entry
            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeQualification),
                entity.QualificationId.ToString(),
                oldSnapshot,  // safe snapshot
                new
                {
                    entity.QualificationId,
                    entity.Qualification,
                    entity.Specialization,
                    entity.University,
                    entity.Institute,
                    entity.MediumOfInstruction,
                    entity.YearOfPassing,
                    entity.CourseType,
                    entity.CourseAppraisal,
                    entity.StatusId,
                    entity.ReasonId,
                    entity.EditedBy,
                    entity.EditedAt
                },
                dto.ReasonToEdit ?? "Employee Qualification Updated",
                userId,
                ct
            );

            // 7️⃣ Update ReasonId after logging
            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }


        public async Task<bool> DeleteEmployeeQualificationAsync(int qualificationId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(qualificationId, ct)
                         ?? throw new KeyNotFoundException($"Qualification {qualificationId} not found.");

            var oldSnapshot = entity;

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            

            var reasonId = await _auditRepository.AddAsync(nameof(EmployeeOtherCourse),
                entity.QualificationId.ToString(),
                oldValue: oldSnapshot,
                newValue: entity,
                reasonText: reasonText ?? "Soft deleted employee other course",
                deletedBy,
                ct);

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }
        public async Task UpdateEmployeeQualificationStatus(
    int qualificationId,
    int statusId,
    int userId,
    CancellationToken cancellationToken = default)
        {
            if (qualificationId <= 0)
                throw new ArgumentException("Invalid qualification ID.", nameof(qualificationId));

            if (statusId <= 0)
                throw new ArgumentException("Invalid status ID.", nameof(statusId));

            var qualification = await _repo.GetByIdAsync(qualificationId, cancellationToken);

            if (qualification == null)
                throw new KeyNotFoundException("Employee qualification record not found.");

            var newStatus = await _repo.GetStatusById(statusId, cancellationToken)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found in the database.");

            var pendingStatus = await _repo.GetStatusByAction("Pending", cancellationToken);
            var approvedStatus = await _repo.GetStatusByAction("Approved", cancellationToken);
            var rejectedStatus = await _repo.GetStatusByAction("Rejected", cancellationToken);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");
            if (qualification.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                // Pending → Approved / Rejected
            }
            else if (qualification.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                // Rejected → Approved
            }
            else if (qualification.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The record is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {qualification.StatusId} to {newStatus.StatusId}.");
            }
            var oldValue = JsonSerializer.Serialize(new
            {
                qualification.QualificationId,
                qualification.UserId,
                qualification.Qualification,
                qualification.Specialization,
                qualification.University,
                qualification.Institute,
                qualification.YearOfPassing,
                qualification.StatusId,
                qualification.CreatedAt,
                qualification.EditedAt,
                qualification.EditedBy
            });
            qualification.StatusId = newStatus.StatusId;
            qualification.EditedBy = userId;
            qualification.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(new
            {
                qualification.QualificationId,
                qualification.UserId,
                qualification.Qualification,
                qualification.Specialization,
                qualification.University,
                qualification.Institute,
                qualification.YearOfPassing,
                qualification.StatusId,
                qualification.CreatedAt,
                qualification.EditedAt,
                qualification.EditedBy
            });
            await _auditRepository.AddAsync(
                TableConstants.EmployeeQualification,
                qualification.QualificationId.ToString(),
                oldValue,
                newValue,
                $"{newStatus.StatusAction} Employee Qualification Record",
                userId);
            await _repo.UpdateEmployeeQualificationStatus(
                qualificationId, statusId, userId, cancellationToken);
        }

        public async Task<List<PendingApprovalDto>> GetPendingEmployeeQualificationsAsync(CancellationToken ct = default)
        {
            // 1. Fetch "Pending" status
            var statusObj = await _statusRepository.GetStatusByAction("Pending", ct)
                             ?? throw new Exception("Pending status not found.");

            // 2. Fetch checklist metadata for Employee Qualification
            var checkListObj = await _masterRepo.GetApproveCheckListByAction("Academy Qualification", ct)
                             ?? throw new Exception("Checklist metadata not found for 'Academy Qualification'.");

            // 3. Query all records (paged, similar to your repo pattern)
            var (pendingList, count) = await _repo.GetAsync(
                userId: null,
                isActive: null,
                pageNo: 1,
                pageSize: 500,
                companyId: null,   // or pass actual companyId if available
                branchId: null,    // or pass actual branchId if available
                ct: ct);

            // 4. Filter only Pending and order
            var pendingRecords = pendingList
                .Where(eq => eq.StatusId == statusObj.StatusId)
                .OrderByDescending(eq => eq.QualificationId);

            // 5. Map to PendingApprovalDto
            return pendingRecords.Select(eq => new PendingApprovalDto
            {
                RecordId = eq.QualificationId,
                CreatedDate = eq.CreatedAt ?? DateTime.MinValue,
                ChecklistId = checkListObj.ApproveCheckListId,
                ChecklistName = checkListObj.CheckListName,
                UserId = (int)eq.UserId,
                EmployeeCode = eq.User?.EmployeeCode ?? string.Empty,
                EmployeeName = eq.User?.UserName ?? string.Empty,
                StatusId = (int)eq.StatusId,
                StatusName = eq.Status?.StatusAction ?? string.Empty
            }).ToList();
        }

    }
}
