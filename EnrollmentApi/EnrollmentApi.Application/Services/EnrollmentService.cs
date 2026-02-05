using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EnrollmentApi.Application.Interfaces;
using EnrollmentApi.Application.Models;
using EnrollmentApi.Domain.Repositories;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Application.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _repository;
        private readonly ILogger<EnrollmentService> _logger;

        public EnrollmentService(IEnrollmentRepository repository, ILogger<EnrollmentService> logger)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<EnrollmentResponse> AddEnrollmentAsync(EnrollmentRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var entity = new Enrollment
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                State = request.State
            };

            var createdEntity = await _repository.AddEnrollmentAsync(entity);

            return new EnrollmentResponse
            {
                Success = true,
                EnrollmentId = createdEntity.EnrollmentId,
                Data = new EnrollmentRecord
                {
                    EnrollmentId = createdEntity.EnrollmentId,
                    FirstName = createdEntity.FirstName,
                    LastName = createdEntity.LastName,
                    DateOfBirth = createdEntity.DateOfBirth,
                    State = createdEntity.State,
                    CreatedUtc = createdEntity.CreatedUtc
                },
                Message = "Enrollment added successfully."
            };
        }

        public async Task<EnrollmentResponse> GetEnrollmentAsync(int id)
        {
            if (id <= 0) throw new ArgumentException("Invalid ID", nameof(id));

            var entity = await _repository.GetEnrollmentByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Enrollment not found.");

            return new EnrollmentResponse
            {
                Success = true,
                EnrollmentId = entity.EnrollmentId,
                Data = new EnrollmentRecord
                {
                    EnrollmentId = entity.EnrollmentId,
                    FirstName = entity.FirstName,
                    LastName = entity.LastName,
                    DateOfBirth = entity.DateOfBirth,
                    State = entity.State,
                    CreatedUtc = entity.CreatedUtc
                },
                Message = "Enrollment retrieved successfully."
            };
        }

        public async Task<List<EnrollmentRecord>> GetAllEnrollmentsAsync()
        {
            var entities = await _repository.GetAllEnrollmentsAsync();

            var records = new List<EnrollmentRecord>();
            foreach (var entity in entities)
            {
                records.Add(new EnrollmentRecord
                {
                    EnrollmentId = entity.EnrollmentId,
                    FirstName = entity.FirstName,
                    LastName = entity.LastName,
                    DateOfBirth = entity.DateOfBirth,
                    State = entity.State,
                    CreatedUtc = entity.CreatedUtc
                });
            }

            return records;
        }

        public async Task<EnrollmentResponse> UpdateEnrollmentAsync(int id, EnrollmentRequest request)
        {
            if (id <= 0) throw new ArgumentException("Invalid ID", nameof(id));
            if (request == null) throw new ArgumentNullException(nameof(request));

            var entity = await _repository.GetEnrollmentByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Enrollment not found.");

            entity.FirstName = request.FirstName;
            entity.LastName = request.LastName;
            entity.DateOfBirth = request.DateOfBirth;
            entity.State = request.State;

            await _repository.UpdateEnrollmentAsync(entity);

            return new EnrollmentResponse
            {
                Success = true,
                EnrollmentId = entity.EnrollmentId,
                Data = new EnrollmentRecord
                {
                    EnrollmentId = entity.EnrollmentId,
                    FirstName = entity.FirstName,
                    LastName = entity.LastName,
                    DateOfBirth = entity.DateOfBirth,
                    State = entity.State,
                    CreatedUtc = entity.CreatedUtc
                },
                Message = "Enrollment updated successfully."
            };
        }

        public async Task<EnrollmentResponse> DeleteEnrollmentAsync(int id)
        {
            if (id <= 0) throw new ArgumentException("Invalid ID", nameof(id));

            var entity = await _repository.GetEnrollmentByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Enrollment not found.");

            await _repository.DeleteEnrollmentAsync(id);

            return new EnrollmentResponse
            {
                Success = true,
                Message = "Enrollment deleted successfully."
            };
        }

        public async Task BulkAddEnrollmentsAsync(List<EnrollmentRequest> requests)
        {
            if (requests == null || requests.Count == 0) throw new ArgumentException("Requests cannot be null or empty.", nameof(requests));

            var entities = new List<Enrollment>();
            foreach (var request in requests)
            {
                entities.Add(new Enrollment
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    DateOfBirth = request.DateOfBirth,
                    State = request.State
                });
            }

            await _repository.BulkAddEnrollmentsAsync(entities);
        }

        public async Task<List<EnrollmentRecord>> SearchEnrollmentAsync(string nameFragment, string state, DateTime? minDob, DateTime? maxDob)
        {
            var entities = await _repository.SearchEnrollmentAsync(nameFragment, state, minDob, maxDob);

            var records = new List<EnrollmentRecord>();
            foreach (var entity in entities)
            {
                records.Add(new EnrollmentRecord
                {
                    EnrollmentId = entity.EnrollmentId,
                    FirstName = entity.FirstName,
                    LastName = entity.LastName,
                    DateOfBirth = entity.DateOfBirth,
                    State = entity.State,
                    CreatedUtc = entity.CreatedUtc
                });
            }

            return records;
        }
    }
}