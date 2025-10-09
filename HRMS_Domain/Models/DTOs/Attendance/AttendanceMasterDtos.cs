using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{

    public sealed record StatusCreateDto(string StatusName);
    public sealed record StatusUpdateDto(string StatusName);
    public sealed record StatusOutDto(int StatusId, string StatusCode, string StatusName, bool IsActive);

    // PUNCH TYPE
    public sealed record PunchTypeCreateDto(string PunchTypeName);
    public sealed record PunchTypeUpdateDto(string PunchTypeName);
    public sealed record PunchTypeOutDto(int PunchTypeId, string PunchTypeCode, string PunchTypeName, bool IsActive);

    // PUNCH MODE
    public sealed record PunchModeCreateDto(string PunchModeName);
    public sealed record PunchModeUpdateDto(string PunchModeName);
    public sealed record PunchModeOutDto(int PunchModeId, string PunchModeCode, string PunchModeName, bool IsActive);

    // DEVICE TYPE
    public sealed record DeviceTypeCreateDto(string DeviceTypeName);
    public sealed record DeviceTypeUpdateDto(string DeviceTypeName);
    public sealed record DeviceTypeOutDto(int DeviceTypeId, string DeviceTypeCode, string DeviceTypeName, bool IsActive);

    // REGULARIZATION TYPE
    public sealed record RegTypeCreateDto(string RegularizationTypeName);
    public sealed record RegTypeUpdateDto(string RegularizationTypeName);
    public sealed record RegTypeOutDto(int RegularizationTypeId, string RegularizationTypeCode, string RegularizationTypeName, bool IsActive);

    // ATTENDANCE DEVICE
    public sealed record AttendanceDeviceCreateDto(string DeviceName, int DeviceTypeId);
    public sealed record AttendanceDeviceUpdateDto(string DeviceName, int DeviceTypeId);
    public sealed record AttendanceDeviceOutDto(int DeviceId, string DeviceName, int DeviceTypeId, bool IsActive);
   
    // AttendanceLocations (CRUD)
    public sealed record LocationCreateDto(string LocationName, decimal? Latitude, decimal? Longitude, int RadiusMeters = 200, bool IsGeoFencingEnabled = false, bool IsActive = true);
    public sealed record LocationUpdateDto(string LocationName, decimal? Latitude, decimal? Longitude, int RadiusMeters, bool IsGeoFencingEnabled, bool IsActive);
    public sealed record LocationOutDto(int LocationId, string LocationName, decimal? Latitude, decimal? Longitude, int RadiusMeters, bool IsGeoFencingEnabled, bool IsActive);
}
