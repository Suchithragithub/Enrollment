using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EnrollmentApi.Application.Models;

namespace EnrollmentApi.Application.Interfaces
{
    public interface IEnrollmentService
    {
        Task<EnrollmentResponse> AddEnrollmentAsync(EnrollmentRequest request);
        Task<EnrollmentResponse> GetEnrollmentAsync(int id);
        Task<List<EnrollmentRecord>> GetAllEnrollmentsAsync();
        Task<EnrollmentResponse> UpdateEnrollmentAsync(int id, EnrollmentRequest request);
        Task<EnrollmentResponse> DeleteEnrollmentAsync(int id);
        Task BulkAddEnrollmentsAsync(List<EnrollmentRequest> requests);
        Task<List<EnrollmentRecord>> SearchEnrollmentAsync(string nameFragment, string state, DateTime? minDob, DateTime? maxDob);
    }
}