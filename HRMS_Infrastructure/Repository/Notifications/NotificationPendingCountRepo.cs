using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRMS_Infrastructure.Interfaces.Notifications;
using Microsoft.EntityFrameworkCore;
namespace HRMS_Infrastructure.Repository.Notifications
{
    public class NotificationPendingCountRepo: INotificationPendingCount
    {
        private readonly HRMSDbContext _hRMSDbContext;
        public NotificationPendingCountRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<int> GetPendingAttendanceRegularizationCount(int reportingToId, CancellationToken cancellationToken = default)
        {
            int statusId = await _hRMSDbContext.AttendanceStatusMasters
                .Where(ars => ars.StatusCode == AttendanceConstants.Pending)
                .Select(ars => ars.StatusId)
                .FirstOrDefaultAsync(cancellationToken);
            var count =await _hRMSDbContext.AttendanceRegularizations
                .Where(ar => ar.ReviewerUserId == reportingToId && ar.StatusId == statusId && ar.IsRead== false && ar.IsActive == true)
                .CountAsync(cancellationToken);
           return count;
        }

        public async Task<int> GetPendingCompOffCount(int reportingToId, CancellationToken cancellationToken = default)
        {
            int statusId = await _hRMSDbContext.AttendanceStatusMasters
                .Where(ars => ars.StatusCode == AttendanceConstants.Pending)
                .Select(ars => ars.StatusId)
                .FirstOrDefaultAsync(cancellationToken);
            var count = await _hRMSDbContext.CompOffMasters.Include(co=>co.User)
                .Where(ar => ar.User.ReportingTo == reportingToId && ar.StatusId == statusId && ar.IsRead == false && ar.IsActive==true)
                .CountAsync(cancellationToken);
            return count;
        }
        public async Task<int> GetPendingLeaveApproveCount(int reportingToId, CancellationToken cancellationToken = default)
        {
   
            var count = await _hRMSDbContext.LeaveTransactions.Include(lt=>lt.Emp)
                .Where(ar => ar.Emp.ReportingTo == reportingToId && ar.LeaveStatus == LeaveStatusConstants.Pending && ar.IsRead == false && ar.IsActive==true)
                .CountAsync(cancellationToken);
            return count;
        }
        public async Task<int> GetPendingWFHCount(int reportingToId, CancellationToken cancellationToken = default)
        {      
            var count = await _hRMSDbContext.WfhTransactions.Include(wt=>wt.Emp)
                .Where(ar => ar.Emp.ReportingTo == reportingToId && ar.Status == LeaveStatusConstants.Pending && ar.IsRead == false && ar.IsActive == true)
                .CountAsync(cancellationToken);
            return count;
        }
    }
}
