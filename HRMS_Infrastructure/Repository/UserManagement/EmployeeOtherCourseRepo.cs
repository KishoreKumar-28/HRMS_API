using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class EmployeeOtherCourseRepo : IEmployeeOtherCourseData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public EmployeeOtherCourseRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<(IEnumerable<EmployeeOtherCourse> Courses, int TotalCount)> GetEmployeeOtherCoursesAsync(
      int? userId = null,
      bool? isActive = null,
      int pageNo = 1,
      int pageSize = 10,
      Guid? companyId = null,
      short? branchId = null,
      CancellationToken ct = default)
        {
            var query = _hRMSDbContext.EmployeeOtherCourses
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.StatusNavigation)
                .Include(c => c.User) // assuming EmployeeOtherCourse has navigation to User
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(c => c.UserId == userId.Value);

            if (isActive.HasValue)
                query = query.Where(c => c.IsActive == isActive.Value);

            if (companyId.HasValue)
                query = query.Where(c => c.User!.CompanyId == companyId.Value);

            if (branchId.HasValue)
                query = query.Where(c => c.User!.BranchId == branchId.Value);

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (data, totalCount);
        }


        public async Task<EmployeeOtherCourse?> GetByIdAsync(int courseId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.EmployeeOtherCourses
                .FirstOrDefaultAsync(c => c.CourseId == courseId, ct);
        }

        public async Task<EmployeeOtherCourse> AddAsync(EmployeeOtherCourse entity, CancellationToken ct = default)
        {
            _hRMSDbContext.EmployeeOtherCourses.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
            return entity;
        }

        public async Task UpdateAsync(EmployeeOtherCourse entity, CancellationToken ct = default)
        {
          

            _hRMSDbContext.EmployeeOtherCourses.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(EmployeeOtherCourse entity, CancellationToken ct = default)
        {
            _hRMSDbContext.EmployeeOtherCourses.Remove(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }
        public async Task UpdateEmployeeOtherCourseStatus(
    int courseId,
    int statusId,
    int userId,
    CancellationToken cancellationToken = default)
        {
            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(cancellationToken);

            var course = await _hRMSDbContext.EmployeeOtherCourses
                .FirstOrDefaultAsync(c => c.CourseId == courseId, cancellationToken);

            if (course == null)
                throw new KeyNotFoundException("Employee other course record not found.");

            course.StatusId = statusId;
            course.EditedBy = userId;
            course.EditedAt = DateTime.UtcNow;

            _hRMSDbContext.EmployeeOtherCourses.Update(course);
            await _hRMSDbContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        public async Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken)
        {
            return await _hRMSDbContext.Statuses.FirstOrDefaultAsync(s => s.StatusId == statusId, cancellationToken);
        }
        public async Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken)
        {
            return await _hRMSDbContext.Statuses.FirstOrDefaultAsync(s => s.StatusAction == action, cancellationToken);
        }
    }
}
