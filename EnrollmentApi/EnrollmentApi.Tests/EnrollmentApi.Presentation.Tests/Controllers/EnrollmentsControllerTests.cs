using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EnrollmentApi.Presentation.Controllers;
using EnrollmentApi.Application.Interfaces;
using EnrollmentApi.Application.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace EnrollmentApi.Tests.EnrollmentApi.Presentation.Tests.Controllers
{
    public class EnrollmentsControllerTests
    {
        private readonly Mock<IEnrollmentService> _mockService;
        private readonly EnrollmentsController _controller;

        public EnrollmentsControllerTests()
        {
            _mockService = new Mock<IEnrollmentService>();
            _controller = new EnrollmentsController(_mockService.Object);
        }

        [Fact]
        public async Task Post_ShouldReturnOkWithResponse()
        {
            var request = new EnrollmentRequest
            {
                FirstName = "John",
                LastName = "Doe",
                State = "CA",
                DateOfBirth = new DateTime(1995, 1, 1)
            };

            var response = new EnrollmentResponse
            {
                Success = true,
                Message = "Added",
                Data = new EnrollmentRecord
                {
                    EnrollmentId = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    State = "CA"
                }
            };

            _mockService.Setup(s => s.AddEnrollmentAsync(request))
                        .ReturnsAsync(response);

            var result = await _controller.Post(request);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, ok.Value);
            _mockService.Verify(s => s.AddEnrollmentAsync(request), Times.Once);
        }

        [Fact]
        public async Task Get_ShouldReturnOkWithEnrollment()
        {
            var response = new EnrollmentResponse
            {
                Success = true,
                Data = new EnrollmentRecord
                {
                    EnrollmentId = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    State = "CA"
                }
            };

            _mockService.Setup(s => s.GetEnrollmentAsync(1))
                        .ReturnsAsync(response);

            var result = await _controller.Get(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, ok.Value);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkWithEnrollments()
        {
            var records = new List<EnrollmentRecord>
            {
                new EnrollmentRecord { EnrollmentId = 1, FirstName = "John" },
                new EnrollmentRecord { EnrollmentId = 2, FirstName = "Jane" }
            };

            _mockService.Setup(s => s.GetAllEnrollmentsAsync())
                        .ReturnsAsync(records);

            var result = await _controller.GetAll();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(records, ok.Value);
        }

        [Fact]
        public async Task Put_ShouldReturnOkWithUpdatedEnrollment()
        {
            var request = new EnrollmentRequest
            {
                FirstName = "John",
                LastName = "Updated",
                State = "CA",
                DateOfBirth = new DateTime(1995, 1, 1)
            };

            var response = new EnrollmentResponse
            {
                Success = true,
                Message = "Updated",
                Data = new EnrollmentRecord
                {
                    EnrollmentId = 1,
                    FirstName = "John",
                    LastName = "Updated",
                    State = "CA"
                }
            };

            _mockService.Setup(s => s.UpdateEnrollmentAsync(1, request))
                        .ReturnsAsync(response);

            var result = await _controller.Put(1, request);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, ok.Value);
        }

        [Fact]
        public async Task Delete_ShouldReturnOkWithResponse()
        {
            var response = new EnrollmentResponse
            {
                Success = true,
                Message = "Deleted"
            };

            _mockService.Setup(s => s.DeleteEnrollmentAsync(1))
                        .ReturnsAsync(response);

            var result = await _controller.Delete(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, ok.Value);
        }

        [Fact]
        public async Task BulkPost_ShouldReturnOk()
        {
            var requests = new List<EnrollmentRequest>
            {
                new EnrollmentRequest
                {
                    FirstName = "John",
                    LastName = "Doe",
                    State = "CA",
                    DateOfBirth = new DateTime(1995, 1, 1)
                },
                new EnrollmentRequest
                {
                    FirstName = "Jane",
                    LastName = "Smith",
                    State = "NY",
                    DateOfBirth = new DateTime(1994, 1, 1)
                }
            };

            _mockService.Setup(s => s.BulkAddEnrollmentsAsync(requests))
                        .Returns(Task.CompletedTask);

            var result = await _controller.BulkPost(requests);

            // Assert.IsType<OkResult>(result);
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);

            _mockService.Verify(
            s => s.BulkAddEnrollmentsAsync(requests),
            Times.Once
    );

        }

        [Fact]
        public async Task Search_ShouldReturnOkWithResults()
        {
            var records = new List<EnrollmentRecord>
            {
                new EnrollmentRecord { EnrollmentId = 1, FirstName = "John" }
            };

            _mockService.Setup(s =>
                s.SearchEnrollmentAsync("John", "CA", null, null))
                .ReturnsAsync(records);

            var result = await _controller.Search("John", "CA", null, null);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(records, ok.Value);
        }
    }
}
