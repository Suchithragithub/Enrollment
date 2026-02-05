using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnrollmentApi.Application.Services;
using Moq;
using Xunit;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using EnrollmentApi.Domain.Entities;
using EnrollmentApi.Domain.Repositories;
using EnrollmentApi.Application.Models;

namespace EnrollmentApi.Tests.EnrollmentApi.Application.Tests.Services
{
    public class EnrollmentServiceTests
    {
        private readonly Mock<IEnrollmentRepository> _mockRepository;
        private readonly Mock<ILogger<EnrollmentService>> _mockLogger;
        private readonly EnrollmentService _service;

        public EnrollmentServiceTests()
        {
            _mockRepository = new Mock<IEnrollmentRepository>();
            _mockLogger = new Mock<ILogger<EnrollmentService>>();
            _service = new EnrollmentService(_mockRepository.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task AddEnrollment_Should_ReturnSuccessResponse_When_RequestIsValid()
        {
            var request = new EnrollmentRequest
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1995, 1, 1),
                State = "CA"
            };

            var domainEntity = new Enrollment
            {
                EnrollmentId = 1,
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = request.DateOfBirth,
                State = "CA",
                CreatedUtc = DateTime.UtcNow
            };

            _mockRepository
                .Setup(r => r.AddEnrollmentAsync(It.IsAny<Enrollment>()))
                .ReturnsAsync(domainEntity);

            var result = await _service.AddEnrollmentAsync(request);

            result.Success.Should().BeTrue();
            result.EnrollmentId.Should().Be(1);
            result.Data.FirstName.Should().Be("John");

            _mockRepository.Verify(r => r.AddEnrollmentAsync(It.IsAny<Enrollment>()), Times.Once);
        }

        [Fact]
        public async Task GetEnrollment_Should_ReturnEnrollment_When_IdExists()
        {
            var id = 1;

            var domainEntity = new Enrollment
            {
                EnrollmentId = id,
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1995, 1, 1),
                State = "CA",
                CreatedUtc = DateTime.UtcNow
            };

            _mockRepository
                .Setup(r => r.GetEnrollmentByIdAsync(id))
                .ReturnsAsync(domainEntity);

            var result = await _service.GetEnrollmentAsync(id);

            result.Success.Should().BeTrue();
            result.Data.EnrollmentId.Should().Be(id);

            _mockRepository.Verify(r => r.GetEnrollmentByIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetAllEnrollments_Should_ReturnAllEnrollments()
        {
            var domainEntities = new List<Enrollment>
            {
                new Enrollment
                {
                    EnrollmentId = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    DateOfBirth = new DateTime(1995, 1, 1),
                    State = "CA",
                    CreatedUtc = DateTime.UtcNow
                },
                new Enrollment
                {
                    EnrollmentId = 2,
                    FirstName = "Jane",
                    LastName = "Smith",
                    DateOfBirth = new DateTime(1994, 1, 1),
                    State = "NY",
                    CreatedUtc = DateTime.UtcNow
                }
            };

            _mockRepository
                .Setup(r => r.GetAllEnrollmentsAsync())
                .ReturnsAsync(domainEntities);

            var result = await _service.GetAllEnrollmentsAsync();

            result.Should().HaveCount(2);
            result.Select(r => r.EnrollmentId).Should().Contain(new[] { 1, 2 });

            _mockRepository.Verify(r => r.GetAllEnrollmentsAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateEnrollment_Should_ReturnSuccessResponse_When_UpdateIsSuccessful()
        {
            var id = 1;

            var request = new EnrollmentRequest
            {
                FirstName = "John",
                LastName = "Updated",
                DateOfBirth = new DateTime(1995, 1, 1),
                State = "CA"
            };

            var existing = new Enrollment
            {
                EnrollmentId = id,
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = request.DateOfBirth,
                State = "CA",
                CreatedUtc = DateTime.UtcNow
            };

            _mockRepository
                .Setup(r => r.GetEnrollmentByIdAsync(id))
                .ReturnsAsync(existing);

            _mockRepository
                .Setup(r => r.UpdateEnrollmentAsync(It.IsAny<Enrollment>()))
                .ReturnsAsync(existing);

            var result = await _service.UpdateEnrollmentAsync(id, request);

            result.Success.Should().BeTrue();
            result.Data.LastName.Should().Be("Updated");

            _mockRepository.Verify(r => r.UpdateEnrollmentAsync(It.IsAny<Enrollment>()), Times.Once);
        }

        [Fact]
        public async Task UpdateEnrollment_Should_Throw_When_Enrollment_Not_Found()
        {
            var id = 1;

            var request = new EnrollmentRequest
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1995, 1, 1),
                State = "CA"
            };

            _mockRepository
                .Setup(r => r.GetEnrollmentByIdAsync(id))
                .ReturnsAsync((Enrollment?)null);

            Func<Task> act = () => _service.UpdateEnrollmentAsync(id, request);

            await act.Should().ThrowAsync<KeyNotFoundException>();

            _mockRepository.Verify(r => r.UpdateEnrollmentAsync(It.IsAny<Enrollment>()), Times.Never);
        }

        [Fact]
        public async Task DeleteEnrollment_Should_ReturnSuccessResponse_When_DeletionIsSuccessful()
        {
            // Arrange
            var id = 1;

            _mockRepository.Setup(repo => repo.GetEnrollmentByIdAsync(id))
                .ReturnsAsync(new Enrollment
                {
                    EnrollmentId = id,
                    FirstName = "John",
                    LastName = "Doe",
                    DateOfBirth = new DateTime(1995, 1, 1),
                    State = "CA",
                    CreatedUtc = DateTime.UtcNow
                });

            _mockRepository.Setup(repo => repo.DeleteEnrollmentAsync(id))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.DeleteEnrollmentAsync(id);

            // Assert
            result.Should().BeEquivalentTo(new EnrollmentResponse
            {
                Success = true,
                Message = "Enrollment deleted successfully."
            });

            _mockRepository.Verify(repo => repo.GetEnrollmentByIdAsync(id), Times.Once);
            _mockRepository.Verify(repo => repo.DeleteEnrollmentAsync(id), Times.Once);
        }


        [Fact]
        public async Task SearchEnrollment_Should_ReturnMatchingEnrollments()
        {
            var domainEntities = new List<Enrollment>
            {
                new Enrollment
                {
                    EnrollmentId = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    DateOfBirth = new DateTime(1995, 1, 1),
                    State = "CA",
                    CreatedUtc = DateTime.UtcNow
                }
            };

            _mockRepository
                .Setup(r => r.SearchEnrollmentAsync("John", "CA", null, null))
                .ReturnsAsync(domainEntities);

            var result = await _service.SearchEnrollmentAsync("John", "CA", null, null);

            result.Should().HaveCount(1);
            result.First().EnrollmentId.Should().Be(1);
        }

        [Fact]
        public async Task BulkAddEnrollments_Should_Call_Repository_With_Enrollments()
        {
            var requests = new List<EnrollmentRequest>
            {
                new EnrollmentRequest { FirstName = "A", LastName = "B", DateOfBirth = DateTime.UtcNow, State = "CA" },
                new EnrollmentRequest { FirstName = "C", LastName = "D", DateOfBirth = DateTime.UtcNow, State = "NY" }
            };

            _mockRepository
                .Setup(r => r.BulkAddEnrollmentsAsync(It.IsAny<List<Enrollment>>()))
                .Returns(Task.CompletedTask);

            await _service.BulkAddEnrollmentsAsync(requests);

            _mockRepository.Verify(
                r => r.BulkAddEnrollmentsAsync(It.IsAny<List<Enrollment>>()),
                Times.Once
            );
        }
    }
}
