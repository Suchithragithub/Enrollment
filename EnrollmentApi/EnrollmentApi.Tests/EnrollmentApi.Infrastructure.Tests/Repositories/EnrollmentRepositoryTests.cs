using Xunit;
using Microsoft.EntityFrameworkCore;
using EnrollmentApi.Infrastructure.Data;
using EnrollmentApi.Infrastructure.Repositories;
using EnrollmentApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnrollmentApi.Tests.EnrollmentApi.Infrastructure.Tests.Repositories
{
    public class EnrollmentRepositoryTests
    {
        private readonly DbContextOptions<EnrollmentDbContext> _dbContextOptions;

        public EnrollmentRepositoryTests()
        {
            _dbContextOptions = new DbContextOptionsBuilder<EnrollmentDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
        }

        private Enrollment CreateEnrollment(int id, string firstName = "John", string state = "CA")
        {
            return new Enrollment
            {
                EnrollmentId = id,
                FirstName = firstName,
                LastName = "Doe",
                State = state,
                DateOfBirth = DateTime.UtcNow.AddYears(-25),
                CreatedUtc = DateTime.UtcNow
            };
        }

        [Fact]
        public async Task AddEnrollmentAsync_Should_Add_Enrollment()
        {
            using var context = new EnrollmentDbContext(_dbContextOptions);
            var repository = new EnrollmentRepository(context);

            var enrollment = CreateEnrollment(1);

            await repository.AddEnrollmentAsync(enrollment);

            var result = await context.Enrollments.FindAsync(1);
            Assert.NotNull(result);
        }

        [Fact]
        public async Task GetEnrollmentByIdAsync_Should_Return_Enrollment()
        {
            using var context = new EnrollmentDbContext(_dbContextOptions);
            var repository = new EnrollmentRepository(context);

            var enrollment = CreateEnrollment(2);
            context.Enrollments.Add(enrollment);
            await context.SaveChangesAsync();

            var result = await repository.GetEnrollmentByIdAsync(2);

            Assert.NotNull(result);
            Assert.Equal(2, result!.EnrollmentId);
        }

        [Fact]
        public async Task GetAllEnrollmentsAsync_Should_Return_All()
        {
            using var context = new EnrollmentDbContext(_dbContextOptions);
            var repository = new EnrollmentRepository(context);

            context.Enrollments.AddRange(
                CreateEnrollment(3),
                CreateEnrollment(4)
            );

            await context.SaveChangesAsync();

            var result = await repository.GetAllEnrollmentsAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task UpdateEnrollmentAsync_Should_Update_Enrollment()
        {
            using var context = new EnrollmentDbContext(_dbContextOptions);
            var repository = new EnrollmentRepository(context);

            var enrollment = CreateEnrollment(5);
            context.Enrollments.Add(enrollment);
            await context.SaveChangesAsync();

            enrollment.FirstName = "Updated";

            await repository.UpdateEnrollmentAsync(enrollment);

            var result = await context.Enrollments.FindAsync(5);
            Assert.Equal("Updated", result!.FirstName);
        }

        [Fact]
        public async Task DeleteEnrollmentAsync_Should_Remove_Enrollment()
        {
            using var context = new EnrollmentDbContext(_dbContextOptions);
            var repository = new EnrollmentRepository(context);

            var enrollment = CreateEnrollment(6);
            context.Enrollments.Add(enrollment);
            await context.SaveChangesAsync();

            await repository.DeleteEnrollmentAsync(6);

            var result = await context.Enrollments.FindAsync(6);
            Assert.Null(result);
        }

        [Fact]
        public async Task BulkAddEnrollmentsAsync_Should_Add_Multiple()
        {
            using var context = new EnrollmentDbContext(_dbContextOptions);
            var repository = new EnrollmentRepository(context);

            var enrollments = new List<Enrollment>
            {
                CreateEnrollment(7),
                CreateEnrollment(8)
            };

            await repository.BulkAddEnrollmentsAsync(enrollments);

            Assert.Equal(2, await context.Enrollments.CountAsync());
        }

        [Fact]
        public async Task SearchEnrollmentAsync_Should_Return_Matching_Enrollments()
        {
            using var context = new EnrollmentDbContext(_dbContextOptions);
            var repository = new EnrollmentRepository(context);

            context.Enrollments.AddRange(
                CreateEnrollment(9, "John", "CA"),
                CreateEnrollment(10, "Jane", "NY")
            );

            await context.SaveChangesAsync();

            var result = await repository.SearchEnrollmentAsync(
                name: "John",
                state: "CA",
                from: null,
                to: null
            );

            Assert.Single(result);
            Assert.Equal("John", result[0].FirstName);
        }
    }
}
