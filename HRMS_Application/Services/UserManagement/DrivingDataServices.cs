using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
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
                CreatedByName = d.CreatedByNavigation != null ? d.CreatedByNavigation?.UserName ?? string.Empty : string.Empty,
                EditedBy = d.EditedBy,
                EditedByName = d.EditedByNavigation != null ? d.EditedByNavigation?.UserName ?? string.Empty : string.Empty,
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
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            AppLogger.Info($"[Service] Creating driving data for UserId={dto.UserId} by UserId={loggedInUserId}");

            dto.HasLicense ??= false;
            if(dto.UserId==null || dto.UserId<=0)
            {
                throw new ValidationException("UserId is required.");
            }
            if (dto.HasLicense == false)
            {
                dto.LicenseNo = null;
                dto.TwoWheeler = null;
                dto.FourWheeler = null;
                dto.National = null;
                dto.International = null;
                dto.PlaceOfIssue = null;
                dto.ValidMonth = null;
                dto.ValidYear = null;

                var userDrivingData = await _drivingDataRepo.GetByUserIdAsync((int)dto.UserId, ct);

                if (userDrivingData != null && userDrivingData.Any(d => d.IsActive==true && d.HasLicense == false))
                {
                    throw new ValidationException("Driving data already exists for this user.");
                }
                else if (userDrivingData != null && userDrivingData.Any(d => d.IsActive == true && d.HasLicense == true))
                {
                    var activeDrivingDataList = userDrivingData
                        .Where(d => d.IsActive == true && d.HasLicense == true)
                        .ToList();

                    foreach (var activeDrivingData in activeDrivingDataList)
                    {
                        var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(activeDrivingData));

                        activeDrivingData.IsActive = false;
                        activeDrivingData.EditedBy = loggedInUserId;
                        activeDrivingData.EditedAt = DateTime.UtcNow;

                        //DetachNavigationProperties(activeDrivingData);
                        await _drivingDataRepo.UpdateAsync(activeDrivingData, ct);

                        var newSnapshot = JsonSerializer.Serialize(ToAuditObject(activeDrivingData));

                        var auditLogId = await _auditRepository.AddAsync(
                            nameof(DrivingDatum),
                            activeDrivingData.Dlid.ToString(),
                            oldSnapshot,
                            newSnapshot,
                            $"Driving license disabled by {loggedInUserId}",
                            loggedInUserId,
                            ct
                        );

                        activeDrivingData.ReasonId = auditLogId;
                        //DetachNavigationProperties(activeDrivingData);
                        await _drivingDataRepo.UpdateAsync(activeDrivingData, ct);
                    }
                }
            }
            else if (dto.HasLicense == true)
            {
                var userDrivingData = await _drivingDataRepo.GetByUserIdAsync((int)dto.UserId, ct);

                if (userDrivingData != null && userDrivingData.Any(d => d.IsActive == true && d.HasLicense == false))
                {
                    var activeDrivingDataList = userDrivingData
                        .Where(d => d.IsActive == true && d.HasLicense == false)
                        .ToList();

                    foreach (var activeDrivingData in activeDrivingDataList)
                    {
                        var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(activeDrivingData));

                        activeDrivingData.IsActive = false;
                        activeDrivingData.EditedBy = loggedInUserId;
                        activeDrivingData.EditedAt = DateTime.UtcNow;

                        //DetachNavigationProperties(activeDrivingData);
                        await _drivingDataRepo.UpdateAsync(activeDrivingData, ct);

                        var newSnapshot = JsonSerializer.Serialize(ToAuditObject(activeDrivingData));

                        var auditLogId = await _auditRepository.AddAsync(
                            nameof(DrivingDatum),
                            activeDrivingData.Dlid.ToString(),
                            oldSnapshot,
                            newSnapshot,
                            $"New driving license added by {loggedInUserId}",
                            loggedInUserId,
                            ct
                        );

                        activeDrivingData.ReasonId = auditLogId;
                        //DetachNavigationProperties(activeDrivingData);
                        await _drivingDataRepo.UpdateAsync(activeDrivingData, ct);
                    }
                }
            }

            if (await _drivingDataRepo.IsDuplicateLicenseAsync(dto, ct))
                throw new InvalidOperationException("Duplicate driving license found for this user.");

            var entity = new DrivingDatum
            {
                UserId = dto.UserId!.Value,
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
                nameof(DrivingDatum),
                entity.Dlid.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new Driving Data",
                loggedInUserId,
                ct
            );

            entity.ReasonId = auditId;
           // DetachNavigationProperties(entity);
            await _drivingDataRepo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] DrivingData created successfully. DlId={entity.Dlid}");
            return true;
        }

        //private static void DetachNavigationProperties(DrivingDatum entity)
        //{
        //    entity.User = null!;
        //    entity.CreatedByNavigation = null;
        //    entity.EditedByNavigation = null;
        //}


        public async Task<bool> UpdateDrivingDataAsync(DrivingDatumInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.Dlid <= 0) throw new ArgumentException("Dlid is required.", nameof(dto.Dlid));

            AppLogger.Info($"[Service] Updating DrivingData DlId={dto.Dlid} by UserId={loggedInUserId}");
            dto.HasLicense ??= false;
            if (dto.UserId == null || dto.UserId <= 0)
            {
                throw new ValidationException("UserId is required.");
            }
            if (dto.HasLicense.HasValue && dto.HasLicense.Value == false)
            {
                var userDrivingData = await _drivingDataRepo.GetByUserIdAsync((int)dto.UserId, ct);
                if (userDrivingData == null || !userDrivingData.Any())
                    return true; 

                foreach (var drivingDatum in userDrivingData)
                {
                    var oldSnapshotObj = ToAuditObject(drivingDatum); 

                    drivingDatum.IsActive = false;
                    drivingDatum.EditedBy = loggedInUserId;
                    drivingDatum.EditedAt = DateTime.UtcNow;

                    //// Update + audit in one go
                    //await _passportDataRepo.UpdateAsync(passport, ct);

                    var auditIdVal = await _auditRepository.AddAsync(
                        nameof(DrivingDatum),
                        drivingDatum.Dlid.ToString(),
                        oldSnapshotObj,
                        ToAuditObject(drivingDatum),
                        dto.ReasonToEdit ?? "Deactivated driving license (HasLicense = false)",
                        loggedInUserId,
                        ct);

                    drivingDatum.ReasonId = auditIdVal;

                }

                await _drivingDataRepo.SaveChangesAsync(ct);
                
            }


            var entity = await _drivingDataRepo.GetByIdAsync(dto.Dlid, ct);
            if (entity == null) throw new KeyNotFoundException($"Driving record {dto.Dlid} not found.");

            //if (await _drivingDataRepo.IsDuplicateLicenseAsync(dto, ct))
            //    throw new InvalidOperationException("Duplicate driving license found for this user.");

            var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(entity));
            if(dto.HasLicense==false)
            {
                dto.LicenseNo = null;
                dto.TwoWheeler = null;
                dto.FourWheeler = null;
                dto.National = null;
                dto.International = null;
                dto.PlaceOfIssue = null;
                dto.ValidMonth = null;
                dto.ValidYear = null;
            }

            entity.HasLicense = dto.HasLicense;
            entity.TwoWheeler = dto.TwoWheeler;
            entity.FourWheeler = dto.FourWheeler;
            entity.National = dto.National;
            entity.International = dto.International;
            entity.LicenseNo = dto.LicenseNo;
            entity.PlaceOfIssue = dto.PlaceOfIssue;
            entity.ValidMonth = dto.ValidMonth;
            entity.ValidYear = dto.ValidYear;
            entity.IsActive = true; 
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _drivingDataRepo.UpdateAsync(entity, ct);
            var newSnapshot = JsonSerializer.Serialize(ToAuditObject(entity));
            var auditId = await _auditRepository.AddAsync(
                nameof(DrivingDatum),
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
        public static DrivingDataDto ToAuditObject(DrivingDatum entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            return new DrivingDataDto
            {
                Dlid = entity.Dlid,
                UserId = entity.UserId,
                HasLicense = entity.HasLicense,
                TwoWheeler = entity.TwoWheeler,
                FourWheeler = entity.FourWheeler,
                National = entity.National,
                International = entity.International,
                LicenseNo = entity.LicenseNo,
                IsActive = entity.IsActive,
                PlaceOfIssue = entity.PlaceOfIssue,
                ValidMonth = entity.ValidMonth,
                ValidYear = entity.ValidYear,
                CreatedBy= entity.CreatedBy,
                EditedBy= entity.EditedBy,
                CreatedAt = entity.CreatedAt,
                EditedAt= entity.EditedAt,
                ReasonName = entity.ReasonId.HasValue
                    ? $"Audit Reason ID: {entity.ReasonId}"
                    : string.Empty
            };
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
                CreatedByName = d.CreatedByNavigation != null ? d.CreatedByNavigation?.UserName ?? string.Empty : string.Empty,

                EditedBy = d.EditedBy,
                EditedByName = d.EditedByNavigation != null ? d.EditedByNavigation?.UserName ?? string.Empty : string.Empty,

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

