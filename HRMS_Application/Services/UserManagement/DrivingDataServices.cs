using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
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
    int? userId = null,
    int? dlId = null,
    bool? isActive = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching DrivingData. UserId={userId}, DlId={dlId}, IsActive={isActive}, PageNo={pageNo}, PageSize={pageSize}");

            var (data, totalCount) = await _drivingDataRepo.GetDrivingDataListAsync(userId, dlId, isActive, pageNo, pageSize, ct);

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
        public class PagedResult<T>
        {
            public IEnumerable<T> Items { get; set; }
            public int TotalCount { get; set; }
            public int PageNo { get; set; }
            public int PageSize { get; set; }
        }


        public async Task<bool> CreateDrivingDataAsync(DrivingDatumInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            AppLogger.Info($"[Service] Creating driving data for UserId={dto.UserId} by UserId={loggedInUserId}");

            var entity = new DrivingDatum
            {
                UserId = dto.UserId,
                HasLicense = dto.HasLicense,
                TwoWheeler = dto.TwoWheeler,
                FourWheeler = dto.FourWheeler,
                National = dto.National,
                International = dto.International,
                LicenseNo = dto.LicenseNo,
                PlaceOfIssue = dto.PlaceOfIssue,
                ValidMonth = dto.ValidMonth,
                ValidYear = dto.ValidYear,
                IsActive = dto.IsActive,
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

            var entity = await _drivingDataRepo.GetByIdAsync(dto.Dlid, ct);
            if (entity == null) throw new KeyNotFoundException($"Driving record {dto.Dlid} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.UserId = dto.UserId;
            entity.HasLicense = dto.HasLicense;
            entity.TwoWheeler = dto.TwoWheeler;
            entity.FourWheeler = dto.FourWheeler;
            entity.National = dto.National;
            entity.International = dto.International;
            entity.LicenseNo = dto.LicenseNo;
            entity.PlaceOfIssue = dto.PlaceOfIssue;
            entity.ValidMonth = dto.ValidMonth;
            entity.ValidYear = dto.ValidYear;
            entity.IsActive = dto.IsActive;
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
    }
}

