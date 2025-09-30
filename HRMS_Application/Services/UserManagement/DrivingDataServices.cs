using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Application.Services.UserManagement
{
    public class DrivingDataService : IDrivingDataService
    {
        private readonly IDrivingData _drivingDataRepo;
        private readonly IAuditRepository _auditRepository;

        public DrivingDataService(IDrivingData drivingDataRepo, IAuditRepository auditRepository)
        {
            _drivingDataRepo = drivingDataRepo;
            _auditRepository = auditRepository;
        }

        public async Task<PagedResult<DrivingDataDto>> GetDrivingDataListAsync(
      int loggedInUserId,          
      int? userId = null,
      int? dlId = null,
      bool? isActive = null,
      string? searchText = null,    
      int pageNo = 1,
      int pageSize = 10,
      CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching DrivingData. LoggedInUserId={loggedInUserId}, UserId={userId}, DlId={dlId}, IsActive={isActive}, SearchText={searchText}, PageNo={pageNo}, PageSize={pageSize}");

            var (data, totalCount) = await _drivingDataRepo.GetDrivingDataListAsync(userId, dlId, isActive, pageNo, pageSize, ct);

         
            if (userId.HasValue)
            {
                data = data.Where(d => d.UserId == userId.Value).ToList();
                totalCount = data.Count();
            }

            
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lowerSearch = searchText.Trim().ToLower();
                data = data.Where(d =>
                    (d.LicenseNo != null && d.LicenseNo.ToLower().Contains(lowerSearch)) ||
                    (d.PlaceOfIssue != null && d.PlaceOfIssue.ToLower().Contains(lowerSearch)) ||
                    (d.CreatedByNavigation?.UserName != null && d.CreatedByNavigation.UserName.ToLower().Contains(lowerSearch)) ||
                    (d.EditedByNavigation?.UserName != null && d.EditedByNavigation.UserName.ToLower().Contains(lowerSearch))
                ).ToList();

                totalCount = data.Count();
            }

            var result = data.Select(d => new DrivingDataDto
            {
                Dlid = d.Dlid,
                UserId = d.UserId,
                HasLicense = d.HasLicense,
                TwoWheeler = d.TwoWheeler,
                FourWheeler = d.FourWheeler,
                National = d.National,
                International = d.International,
                LicenseNo = d.LicenseNo,
                PlaceOfIssue = d.PlaceOfIssue,
                ValidMonth = d.ValidMonth,
                ValidYear = d.ValidYear,
                IsActive = d.IsActive,
                CreatedBy = d.CreatedBy,
                CreatedByName = d.CreatedByNavigation?.UserName,
                EditedBy = d.EditedBy,
                EditedByName = d.EditedByNavigation?.UserName,
                CreatedAt = d.CreatedAt,
                EditedAt = d.EditedAt,
                ReasonId = d.ReasonId
            });

            AppLogger.Debug($"[Service] Retrieved {result.Count()} driving records. TotalCount={totalCount}");

            return new PagedResult<DrivingDataDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }
        public async Task<bool> CreateDrivingDataAsync(DrivingDatumInDto dto, int loggedInUserId, CancellationToken ct = default)
        {

            //int effectiveUserId = dto.UserId.HasValue && dto.UserId.Value > 0
            //? dto.UserId.Value
            //: loggedInUserId;
           
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            AppLogger.Info($"[Service] Creating driving data for UserId={dto.UserId} by UserId={loggedInUserId}");
            dto.HasLicense ??= false;
            if ((bool)!dto.HasLicense)
            {
                return true;
            }

            var entity = new DrivingDatum
            {
                UserId = dto.UserId.Value,
                HasLicense = dto.HasLicense,
                TwoWheeler = dto.TwoWheeler,
                FourWheeler = dto.FourWheeler,
                National = dto.National,
                International = dto.International,
                LicenseNo = dto.LicenseNo,
                PlaceOfIssue = dto.PlaceOfIssue,
                ValidMonth = dto.ValidMonth,
                ValidYear = dto.ValidYear,
                IsActive = true,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _drivingDataRepo.SaveAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                 nameof(ContactAddress),
            entity.Dlid.ToString(),
            null,
            JsonSerializer.Serialize(entity),
            "Created new  Driving Data",
            loggedInUserId,
            ct
            );

            entity.ReasonId = auditId;
            await _drivingDataRepo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] DrivingData created successfully. DlId={entity.Dlid}");
            return true;
        }

        public async Task<bool> UpdateDrivingDataAsync(DrivingDatumInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.Dlid <= 0) throw new ArgumentException("Dlid is required.", nameof(dto.Dlid));

            AppLogger.Info($"[Service] Updating DrivingData DlId={dto.Dlid} by UserId={loggedInUserId}");
            dto.HasLicense ??= false;
            if (dto.HasLicense.HasValue && dto.HasLicense.Value == false)
            {
                var userDrivingData = await _drivingDataRepo.GetByUserIdAsync((int)dto.UserId, ct);
                if (userDrivingData == null || !userDrivingData.Any())
                    return true; 

                foreach (var drivingDatum in userDrivingData)
                {
                    var oldSnapshotObj = drivingDatum; // keep before change

                    drivingDatum.IsActive = false;
                    drivingDatum.EditedBy = dto.EditedBy.Value;
                    drivingDatum.EditedAt = DateTime.UtcNow;

                    //// Update + audit in one go
                    //await _passportDataRepo.UpdateAsync(passport, ct);

                    var auditIdVal = await _auditRepository.AddAsync(
                        nameof(PassportDatum),
                        drivingDatum.Dlid.ToString(),
                        oldSnapshotObj,
                        drivingDatum,
                        dto.ReasonToEdit ?? "Deactivated driving license (HasLicense = false)",
                        dto.EditedBy.Value,
                        ct);

                    drivingDatum.ReasonId = auditIdVal;

                }

                await _drivingDataRepo.SaveChangesAsync(ct);
                return true;
            }


            var entity = await _drivingDataRepo.GetByIdAsync(dto.Dlid, ct);
            if (entity == null) throw new KeyNotFoundException($"Driving record {dto.Dlid} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

          
            entity.HasLicense = dto.HasLicense;
            entity.TwoWheeler = dto.TwoWheeler;
            entity.FourWheeler = dto.FourWheeler;
            entity.National = dto.National;
            entity.International = dto.International;
            entity.LicenseNo = dto.LicenseNo;
            entity.PlaceOfIssue = dto.PlaceOfIssue;
            entity.ValidMonth = dto.ValidMonth;
            entity.ValidYear = dto.ValidYear;
        
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _drivingDataRepo.UpdateAsync(entity, ct);
            var newSnapshot = JsonSerializer.Serialize(entity);
            var auditId = await _auditRepository.AddAsync(
                nameof(ContactAddress),
            entity.Dlid.ToString(),
            oldSnapshot,
            newSnapshot,
            "Updated contact address",
            loggedInUserId,
            ct
            );

            entity.ReasonId = auditId;
            await _drivingDataRepo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] DrivingData updated successfully. DlId={entity.Dlid}");
            return true;
        }

        public async Task<bool> DeleteDrivingDataAsync(int dlId, int loggedInUserId, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Soft deleting DrivingData DlId={dlId} by UserId={loggedInUserId}");

            var entity = await _drivingDataRepo.GetByIdAsync(dlId, ct);
            if (entity == null) throw new KeyNotFoundException($"Driving record {dlId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _drivingDataRepo.UpdateAsync(entity, ct);
            var newSnapshot = JsonSerializer.Serialize(entity);
            var auditId = await _auditRepository.AddAsync(
                 nameof(DrivingDatum),
            entity.Dlid.ToString(),
            oldSnapshot,
            newSnapshot,
            "Soft deleted contact address",
            loggedInUserId,
            ct
            );

            entity.ReasonId = auditId;
            await _drivingDataRepo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] DrivingData soft deleted successfully. DlId={dlId}");
            return true;
        }
        public async Task<PagedResult<DrivingDataDto>> GetDrivingDataListPagedAsync(
    string? searchText = null,
    int? userId = null,
    int? dlId = null,
    bool? isActive = null,
    int? pageNo = 1,
    int? pageSize = 10,
    CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching DrivingData. UserId={userId}, DlId={dlId}, IsActive={isActive}, SearchText={searchText}, PageNo={pageNo}, PageSize={pageSize}");

            var query = _drivingDataRepo.GetDrivingDataQueryable(searchText, userId, dlId, isActive);

           
            var totalCount = await query.CountAsync(ct);

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                query = query
                    .OrderByDescending(d => d.Dlid)
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value);
            }
            else
            {
                query = query.OrderByDescending(d => d.Dlid);
            }

            var entities = await query.ToListAsync(ct);

            // collect reasonIds for audit logs
            var reasonIds = entities
                .Where(d => d.ReasonId.HasValue)
                .Select(d => d.ReasonId!.Value)
                .Distinct()
                .ToList();

            var reasons = reasonIds.Any()
                ? await _auditRepository.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            var result = entities.Select(d => new DrivingDataDto
            {
                Dlid = d.Dlid,
                UserId = d.UserId,
                HasLicense = d.HasLicense,
                TwoWheeler = d.TwoWheeler,
                FourWheeler = d.FourWheeler,
                National = d.National,
                International = d.International,
                LicenseNo = d.LicenseNo,
                PlaceOfIssue = d.PlaceOfIssue,
                ValidMonth = d.ValidMonth,
                ValidYear = d.ValidYear,
                IsActive = d.IsActive,

                CreatedBy = d.CreatedBy,
                CreatedByName = d.CreatedByNavigation?.UserName,

                EditedBy = d.EditedBy,
                EditedByName = d.EditedByNavigation?.UserName,

                CreatedAt = d.CreatedAt,
                EditedAt = d.EditedAt,

                ReasonId = d.ReasonId,
                ReasonName = d.ReasonId.HasValue && reasonDict.TryGetValue(d.ReasonId.Value, out var reasonName)
                    ? reasonName
                    : null
            });

            AppLogger.Debug($"[Service] Retrieved {result.Count()} driving records. TotalCount={totalCount}");

            return new PagedResult<DrivingDataDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

    }
}

