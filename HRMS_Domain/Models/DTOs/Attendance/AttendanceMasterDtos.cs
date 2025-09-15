using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    // AttendanceStatusMaster
    public sealed record StatusCreateDto(string StatusCode, string StatusName, bool IsCountedAsPresent, bool IsDeductible, bool IsActive = true);
    public sealed record StatusUpdateDto(string StatusName, bool IsCountedAsPresent, bool IsDeductible, bool IsActive);
    public sealed record StatusOutDto(int StatusId, string StatusCode, string StatusName, bool IsCountedAsPresent, bool IsDeductible, bool IsActive);

    // PunchTypeMaster
    public sealed record PunchTypeCreateDto(string PunchTypeCode, string PunchTypeName, bool IsEntry, bool IsActive = true);
    public sealed record PunchTypeUpdateDto(string PunchTypeName, bool IsEntry, bool IsActive);
    public sealed record PunchTypeOutDto(int PunchTypeId, string PunchTypeCode, string PunchTypeName, bool IsEntry, bool IsActive);

    // PunchModeMaster
    public sealed record PunchModeCreateDto(string PunchModeCode, string PunchModeName, bool IsActive = true);
    public sealed record PunchModeUpdateDto(string PunchModeName, bool IsActive);
    public sealed record PunchModeOutDto(int PunchModeId, string PunchModeCode, string PunchModeName, bool IsActive);

    // DeviceTypeMaster
    public sealed record DeviceTypeCreateDto(string DeviceTypeCode, string DeviceTypeName, bool IsActive = true);
    public sealed record DeviceTypeUpdateDto(string DeviceTypeName, bool IsActive);
    public sealed record DeviceTypeOutDto(int DeviceTypeId, string DeviceTypeCode, string DeviceTypeName, bool IsActive);

    // RegularizationTypeMaster
    public sealed record RegTypeCreateDto(string RegularizationTypeCode, string RegularizationTypeName, bool RequiresApproval, bool IsActive = true);
    public sealed record RegTypeUpdateDto(string RegularizationTypeName, bool RequiresApproval, bool IsActive);
    public sealed record RegTypeOutDto(int RegularizationTypeId, string RegularizationTypeCode, string RegularizationTypeName, bool RequiresApproval, bool IsActive);

    // AttendanceLocations (CRUD)
    public sealed record LocationCreateDto(string LocationName, decimal? Latitude, decimal? Longitude, int RadiusMeters = 200, bool IsGeoFencingEnabled = false, bool IsActive = true);
    public sealed record LocationUpdateDto(string LocationName, decimal? Latitude, decimal? Longitude, int RadiusMeters, bool IsGeoFencingEnabled, bool IsActive);
    public sealed record LocationOutDto(int LocationId, string LocationName, decimal? Latitude, decimal? Longitude, int RadiusMeters, bool IsGeoFencingEnabled, bool IsActive);

    // AttendanceDevice (CRUD)
    public record AttendanceDeviceOutDto(
        int DeviceId,
        string DeviceName,
        int DeviceTypeId,
        bool IsActive
    );

    public record AttendanceDeviceCreateDto(
        string DeviceName,
        int DeviceTypeId,
        bool IsActive
    );

    public record AttendanceDeviceUpdateDto(
        string DeviceName,
        int DeviceTypeId,
        bool IsActive
    );
}
