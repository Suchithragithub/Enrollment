using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnrollmentApi.Domain.Entities;
using EnrollmentApi.Domain.Repositories;
using EnrollmentApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnrollmentApi.Infrastructure.Repositories
{
    /// <summary>
    /// Implementation of the IEnrollmentRepository interface using EF Core.
    /// </summary>
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly EnrollmentDbContext _dbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="EnrollmentRepository"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        public EnrollmentRepository(EnrollmentDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        /// <inheritdoc/>
        public async Task<Enrollment> AddEnrollmentAsync(Enrollment enrollment)
        {
            if (enrollment == null)
            {
                throw new ArgumentNullException(nameof(enrollment));
            }

            await _dbContext.Enrollments.AddAsync(enrollment);
            await _dbContext.SaveChangesAsync();
            return enrollment;
        }

        /// <inheritdoc/>
        public async Task<Enrollment?> GetEnrollmentByIdAsync(int id)
        {
            return await _dbContext.Enrollments.AsNoTracking().FirstOrDefaultAsync(e => e.EnrollmentId == id);
        }

        /// <inheritdoc/>
        public async Task<List<Enrollment>> GetAllEnrollmentsAsync()
        {
            return await _dbContext.Enrollments.AsNoTracking().ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<Enrollment?> UpdateEnrollmentAsync(Enrollment enrollment)
        {
            if (enrollment == null)
            {
                throw new ArgumentNullException(nameof(enrollment));
            }

            _dbContext.Enrollments.Update(enrollment);
            await _dbContext.SaveChangesAsync();
            return enrollment;
        }

        /// <inheritdoc/>
        public async Task DeleteEnrollmentAsync(int id)
        {
            var enrollment = await _dbContext.Enrollments.FindAsync(id);
            if (enrollment == null)
            {
                throw new InvalidOperationException($"Enrollment with ID {id} not found.");
            }

            _dbContext.Enrollments.Remove(enrollment);
            await _dbContext.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task<List<Enrollment>> SearchEnrollmentAsync(string? name, string? state, DateTime? from, DateTime? to)
        {
            var query = _dbContext.Enrollments.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(e => e.FirstName.Contains(name) || e.LastName.Contains(name));
            }

            if (!string.IsNullOrEmpty(state))
            {
                query = query.Where(e => e.State == state);
            }

            if (from.HasValue)
            {
                query = query.Where(e => e.CreatedUtc >= from.Value);
            }

            if (to.HasValue)
            {
                query = query.Where(e => e.CreatedUtc <= to.Value);
            }

            return await query.ToListAsync();
        }

        /// <inheritdoc/>
        public async Task BulkAddEnrollmentsAsync(List<Enrollment> enrollments)
        {
            if (enrollments == null || !enrollments.Any())
            {
                throw new ArgumentNullException(nameof(enrollments));
            }

            await _dbContext.Enrollments.AddRangeAsync(enrollments);
            await _dbContext.SaveChangesAsync();
        }
    }
}