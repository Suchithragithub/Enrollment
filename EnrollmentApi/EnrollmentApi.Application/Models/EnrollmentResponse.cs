using System;

namespace EnrollmentApi.Application.Models
{
    public class EnrollmentResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int EnrollmentId { get; set; }
        public EnrollmentRecord Data { get; set; }
    }
}