using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Domain.Repositories
{
    /// <summary>
    /// Repository contract for Enrollment data access.
    /// </summary>
    public interface IEnrollmentRepository
    {
        /// <summary>
        /// Adds a new enrollment.
        /// </summary>
        /// <param name="request">The enrollment request details.</param>
        /// <returns>The ID of the newly created enrollment.</returns>
        Task<Enrollment> AddEnrollmentAsync(Enrollment enrollment);

        /// <summary>
        /// Retrieves an enrollment by its ID.
        /// </summary>
        /// <param name="id">The enrollment ID.</param>
        /// <returns>The enrollment record if found; otherwise, null.</returns>
        Task<Enrollment?> GetEnrollmentByIdAsync(int id);

        /// <summary>
        /// Retrieves all enrollments.
        /// </summary>
        /// <returns>A list of all enrollment records.</returns>
        Task<List<Enrollment>> GetAllEnrollmentsAsync();

        /// <summary>
        /// Updates an existing enrollment.
        /// </summary>
        /// <param name="id">The enrollment ID.</param>
        /// <param name="request">The updated enrollment details.</param>
        /// <returns>The updated enrollment record if successful; otherwise, null.</returns>
        Task<Enrollment?> UpdateEnrollmentAsync(Enrollment enrollment);

        /// <summary>
        /// Deletes an enrollment by its ID.
        /// </summary>
        /// <param name="id">The enrollment ID.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DeleteEnrollmentAsync(int id);

        /// <summary>
        /// Searches for enrollments based on the provided criteria.
        /// </summary>
        /// <param name="name">The name fragment to search for.</param>
        /// <param name="state">The state to filter by.</param>
        /// <param name="from">The start date for the search range.</param>
        /// <param name="to">The end date for the search range.</param>
        /// <returns>A list of matching enrollment records.</returns>
        Task<List<Enrollment>> SearchEnrollmentAsync(string? name, string? state, DateTime? from, DateTime? to);

        /// <summary>
        /// Adds multiple enrollments in bulk.
        /// </summary>
        /// <param name="requests">The list of enrollment requests.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task BulkAddEnrollmentsAsync(List<Enrollment> enrollments);
    }
}