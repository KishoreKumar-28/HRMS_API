using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record PunchRequestDto(
     int? LocationId = null,
     decimal? Latitude = null,
     decimal? Longitude = null,
     IPAddress? IpAddress = null,
     string? Notes = null
 );
}
