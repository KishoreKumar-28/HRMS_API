using HRMS_Application.Interfaces.StatutoryReport;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.StatutoryReport;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.StatutoryReport;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.StatutoryReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.StatutoryReport
{
    public class StatutoryReportService : IStatutoryReportService
    {
        private readonly CurrentUserAccessor _user;
        private readonly IStatutoryReportRepo _attendance;
        public StatutoryReportService(CurrentUserAccessor user, IStatutoryReportRepo attendance)
        {
            _user = user;
            _attendance = attendance;
        }

        public async Task<StatutoryReportDto> GetStatutoryReportAsync(StatutoryRequestDto req, CancellationToken ct)
        {
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();
            var currentUserId = _user.UserIdInt();

            var loguserDetails = await _attendance.GetUserDetailsAsync((int)currentUserId, ct);
            if (loguserDetails == null)
            {
                throw new InvalidOperationException($"User details not found for userId: {currentUserId}");
            }
            // Date mapping
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var from = req.FromDate ?? new DateOnly(today.Year, today.Month, 1);
            var to = req.ToDate ?? new DateOnly(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
            if (to >= today) to = today.AddDays(-1);

            List<int>? employeeIds = null;
            employeeIds = req.EmployeeIds?.ToList();
            var captureData = await _attendance.GetCaptureAttendanceAsync(
                companyId, branchId, from, to,
                req.DepartmentId, req.DivisionId, req.DesignationId,
                employeeIds, null, null,
                null, req.SearchText, ct);
            if(captureData==null)
            {
                throw new InvalidOperationException("No attendance data found for the specified criteria.");
            }

            var statusMasters = await _attendance.GetAttendanceStatusMastersAsync(ct);
            var statusById = statusMasters.ToDictionary(x => x.StatusId);

            var captureByUserDate = captureData
               .GroupBy(x => (x.UserId, x.AttendanceDate))
               .ToDictionary(g => g.Key, g => g.First());

            var userIds = captureData.Select(x => x.UserId).Distinct().ToList();
            var empCodeByUser = captureData
                .GroupBy(x => x.UserId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.EmployeeCode).FirstOrDefault() ?? string.Empty
                );

            var empCodes = empCodeByUser.Values
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            var Records = new List<EmployeeStatutoryDetail>();
            foreach (var userId in userIds.OrderBy(x => x))
            {
                var userRows = captureData.Where(x => x.UserId == userId).ToList();
                if (!userRows.Any()) continue;

                var u = userRows.First();
                var joiningDate = u.JoiningDate ?? DateOnly.MinValue;
                var effectiveFrom = from < joiningDate ? joiningDate : from;

                decimal present = 0, leave = 0, lop = 0, holiday = 0, weekoff = 0, absent = 0, daysToPaid=0;
                decimal casualLeave= 0, sickLeave=0,maternityLeave=0,paternityLeave=0,marriageLeave=0, compensatoryLeave = 0;

                if (userId == null)
                {
                    throw new InvalidOperationException("UserId is null in attendance data.");
                }
                var userDetails = await _attendance.GetUserDetailsAsync((int)userId, ct)
                    ?? throw new InvalidOperationException($"User details not found for userId: {userId}");
                var items = new List<DaywiseAttendance>();
                int Totaldays = 0;
                for (var day = effectiveFrom; day <= to; day = day.AddDays(1))
                {
                    captureByUserDate.TryGetValue((userId, day), out var att);

                    /* ---------------- HALF-DAY COUNTING ---------------- */
                   
                    void CountHalf(int? statusId)
                    {
                        if (!statusId.HasValue) return;
                        if (!statusById.TryGetValue(statusId.Value, out var s)) return;

                        if (s.IsHoliday) holiday += 0.5m;
                        else if (s.IsWeekOff) weekoff += 0.5m;
                        else if (s.IsPresent || s.IsWfh) present += 0.5m;
                        //else if (s.IsLeave) leave += 0.5m;
                        else if (s.IsLossOfPay) lop += 0.5m;
                        else if (s.IsAbsent) absent += 0.5m;
                        else if (s.StatusCode == AttendanceConstants.CasualLeave) casualLeave += 0.5m;
                        else if (s.StatusCode == AttendanceConstants.SickLeave) sickLeave += 0.5m;
                        else if (s.StatusCode == AttendanceConstants.MarriageLeave) marriageLeave += 0.5m;
                        else if (s.StatusCode == AttendanceConstants.MaternityLeave) maternityLeave+= 0.5m;
                        else if (s.StatusCode == AttendanceConstants.PaternityLeave) paternityLeave += 0.5m;
                        else if (s.StatusCode == AttendanceConstants.CompOff) compensatoryLeave += 0.5m;
                    }

                    if (att != null)
                    {
                        CountHalf(att.FirstHalfStatusId);
                        CountHalf(att.SecondHalfStatusId);
                    }
                    else
                    {
                        absent += 1m;
                    }

                    items.Add(new DaywiseAttendance
                    {
                        Key = day.ToString(),
                        Value = att?.AttendanceStatusCode ?? "AA"
                    });
                    Totaldays++;
                }
                leave= casualLeave+ sickLeave+ marriageLeave+ maternityLeave+ paternityLeave+ compensatoryLeave;
                daysToPaid= present + leave + holiday + weekoff;
                Records.Add(new EmployeeStatutoryDetail()
                {
                    UserId = userDetails.UserId,
                    Name = userDetails.UserName,
                    EmployeeCode = userDetails.EmployeeCode??"",
                    DepartmentId = userDetails.DepartmentId??0,
                    DepartmentName = userDetails.Department?.DepartmentName??"",
                    DesignationId = userDetails.DesignationId??0,
                    DesignationName = userDetails.Designation?.DesignationName ?? "",
                    TotalDays = Totaldays,
                    TotalAbsent = absent,
                    TotalPresent = present,
                    TotalCL = casualLeave,
                    TotalCOMP = compensatoryLeave,
                    TotalLOP =lop,
                    TotalMAL=marriageLeave,
                    TotalML=maternityLeave,
                    TotalPL=paternityLeave,
                    TotalSL=sickLeave,
                    TotalLeave=leave,
                    TotalHoliday = holiday,
                    TotalWeekOff = weekoff,
                    NightShiftPresent = 0,
                    NumberOfDaysToPaid= daysToPaid,
                    OvertimeBonus = 0,
                    Attendances = items

                });
            }
            var page = req.Page <= 0 ? 1 : req.Page;
            var size = req.PageSize <= 0 ? 20 : req.PageSize;

            var totalRecords = Records.Count;
            var pagedRecords = Records
    .OrderBy(x => x.EmployeeCode)  
    .Skip((page - 1) * size)
    .Take(size)
    .ToList();

            var result = new PagedResult<EmployeeStatutoryDetail>(
                page,
                size,
                totalRecords,
                pagedRecords
            );

            return new StatutoryReportDto() 
            { 
                EmployeeCode = loguserDetails.EmployeeCode ?? "", 
                UserId = loguserDetails.UserId, 
                Name = loguserDetails.UserName, 
                FromDate = from,
                ToDate = to, 
                Records = result 
            };
        }
        
    }
}
