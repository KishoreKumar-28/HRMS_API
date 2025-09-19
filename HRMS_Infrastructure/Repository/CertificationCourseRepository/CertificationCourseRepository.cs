using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.CertificationCourse;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.CertificationCourseRepository
{
    public class CertificationCourseRepository : ICertificationCourseRepository
    {
        private readonly HRMSDbContext _context;

        public CertificationCourseRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddCertificationCourse(HRMS_Domain.Models.Entity.CertificationCourse course, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);
            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }

            course.StatusId = status.StatusId;

            _context.CertificationCourses.Add(course);
            await _context.SaveChangesAsync(cancellationToken);


            await transaction.CommitAsync(cancellationToken);
        }

        public async Task UpdateCertificationCourse(HRMS_Domain.Models.Entity.CertificationCourse course, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            if (course.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only update your own certification courses.");
            }

            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == "Pending" && s.IsActive == true, cancellationToken);

            course.StatusId = status.StatusId;

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<CertificationCourse> GetCertificationCourseById(int courseId)
        {
            return await _context.CertificationCourses.Where(c => c.CourseId == courseId && c.IsActive == true).FirstOrDefaultAsync();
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

        public async Task<(IEnumerable<HRMS_Domain.Models.Entity.CertificationCourse> Courses, int TotalCount)> GetCertificationCourses(
    int userId,
    int? courseId = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
        {
            var query = _context.CertificationCourses
                .Include(c => c.CreatedByNavigation)  
                .Include(c => c.EditedByNavigation)   
                .Include(c => c.User)                 
                .Include(c => c.StatusNavigation)               
                .Where(c => c.IsActive == true && c.UserId == userId);

            if (courseId.HasValue && courseId.Value > 0)
            {
                query = query.Where(c => c.CourseId == courseId.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var courses = await query
                .OrderBy(c => c.CourseId)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (courses, totalCount);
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

        // HR use
        public async Task UpdateCertificationCourseStatus(int courseId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task<IEnumerable<CertificationCourse>> GetCertificationCoursesByStatus(int? courseId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses
                .FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive == true, cancellationToken);

            if (status == null)
            {
                throw new ArgumentException($"Invalid StatusId: {statusId}. Allowed values must exist in Statuses table.");
            }

            if (status.StatusAction == "Pending")
            {
                // custom logic for pending if required
            }
            else if (status.StatusAction == "Approved")
            {
                // custom logic for approved if required
            }

            else if (status.StatusAction == "Rejected")
            {
                // custom logic for rejected if required
            }

            IQueryable<CertificationCourse> query = _context.CertificationCourses
                .Where(c => c.IsActive == true && c.StatusId == statusId);

            if (courseId.HasValue && courseId.Value > 0)
            {
                query = query.Where(c => c.CourseId == courseId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<CertificationCourse> Courses, int TotalCount)> GetCertificationCoursesCombined(
    int? userId = null,
    int? statusId = null,
    int? courseId = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
        {
            IQueryable<CertificationCourse> query = _context.CertificationCourses
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.User)
                .Include(c => c.StatusNavigation)
                .Where(c => c.IsActive == true);

            if (userId.HasValue && userId > 0)
            {
                query = query.Where(c => c.UserId == userId);
            }

            if (statusId.HasValue && statusId > 0)
            {
                var status = await _context.Statuses
                    .FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive, cancellationToken);
                if (status == null)
                    throw new ArgumentException($"Invalid StatusId: {statusId}. Must exist in Statuses table.");
                query = query.Where(c => c.StatusId == statusId);
            }

            if (courseId.HasValue && courseId > 0)
            {
                query = query.Where(c => c.CourseId == courseId);
            }
            
            int totalCount = await query.CountAsync(cancellationToken);

            var courses = await query
                .OrderBy(c => c.CourseId)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (courses, totalCount);
        }

    }
}
