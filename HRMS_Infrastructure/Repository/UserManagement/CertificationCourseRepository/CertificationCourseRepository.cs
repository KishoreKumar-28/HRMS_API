using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement.CertificationCourse;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement.CertificationCourseRepository
{
    public class CertificationCourseRepository : ICertificationCourseRepository
    {
        private readonly HRMSDbContext _context;

        public CertificationCourseRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddCertificationCourse(CertificationCourse course, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

           
            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);
            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }

            if (course.IsCertification == false)
            {
                course.StatusId = null;
            }

            course.StatusId = status.StatusId;

            _context.CertificationCourses.Add(course);
            await _context.SaveChangesAsync(cancellationToken);


            await transaction.CommitAsync(cancellationToken);
        }

        public async Task UpdateCertificationCourse(CertificationCourse course, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            

            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == "Pending" && s.IsActive == true, cancellationToken);

            if (status == null)
                throw new InvalidOperationException("Pending status not found in the database.");

            if (course.IsCertification == false)
            {
                course.StatusId = null;
            }

            course.StatusId = status.StatusId;

            _context.CertificationCourses.Update(course);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<CertificationCourse> GetCertificationCourseById(int courseId)
        {
            return await _context.CertificationCourses.Where(c => c.CourseId == courseId && c.IsActive == true).FirstOrDefaultAsync();
        }

        public async Task<Guid> GetCompanyIdByUserIdAsync(int userId, CancellationToken ct = default)
        {
            return await _context.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.CompanyId)
                .FirstOrDefaultAsync(ct);
        }


        public async Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusId == statusId, cancellationToken);
        }

        public async Task<bool> IsActiveUserExists(int userId, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .AnyAsync(u => u.UserId == userId && u.IsActive == true, cancellationToken);
        }

        public async Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == action, cancellationToken);
        }
      
        public async Task DeleteCertificationCourse(CertificationCourse course, int userId, CancellationToken cancellationToken = default)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }
            if (userId <= 0)
            {
                throw new ArgumentNullException(nameof(userId));
            }
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            _context.CertificationCourses.Update(course);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task SoftDeleteUserCourses(int userId, CancellationToken cancellationToken = default)
        {
            var courses = await _context.CertificationCourses
                .Where(c => c.UserId == userId && c.IsActive == true)
                .ToListAsync(cancellationToken);

            if (!courses.Any()) return;

            foreach (var course in courses)
            {
                course.IsActive = false;
                course.EditedAt = DateTime.UtcNow;
            }

            _context.CertificationCourses.UpdateRange(courses);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> CertificationCourseExistsAsync(int userId, string certificationCourseName, CancellationToken cancellationToken = default)
        {
            return await _context.CertificationCourses
                .AnyAsync(x => x.UserId == userId
                               && x.CertificationCourseName.ToLower() == certificationCourseName.ToLower()                               
                               && x.IsActive == true, cancellationToken);
        }


        // HR use
        public async Task UpdateCertificationCourseStatus(int courseId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        // HR and own use

        public async Task<(IEnumerable<CertificationCourse> Courses, int TotalCount)> GetCertificationCoursesAsync(
     int userId,
     int? courseId = null,
     int? targetUserId = null,
     string? searchText = null,
     int? pageNo = 1,
     int? pageSize = 10,
     Guid? companyId = null,
     short? branchId = null,
     CancellationToken cancellationToken = default)
        {
            var query = _context.CertificationCourses
                .AsNoTracking()
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.User)
                .Include(c => c.Status)
                .Where(c => c.IsActive == true);

            // if HR passes a targetUserId → filter by it
            if (targetUserId.HasValue && targetUserId.Value > 0)
            {
                query = query.Where(c => c.UserId == targetUserId.Value);
            }
            else
            {
                // otherwise always restrict to the caller's own userId
                query = query.Where(c => c.UserId == userId);
            }

            if (courseId.HasValue && courseId.Value > 0)
                query = query.Where(c => c.CourseId == courseId.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var lowered = searchText.ToLower();
                query = query.Where(c =>
                    c.CertificationCourseName.ToLower().Contains(lowered) ||
                    c.InstituteName.ToLower().Contains(lowered));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var courses = await query
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.EditedAt)
                .Skip((pageNo.Value - 1) * pageSize.Value)
                .Take(pageSize.Value)
                .ToListAsync(cancellationToken);

            return (courses, totalCount);
        }

    }
}
