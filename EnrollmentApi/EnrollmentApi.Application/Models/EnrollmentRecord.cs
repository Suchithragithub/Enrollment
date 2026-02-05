using System;

namespace EnrollmentApi.Application.Models
{
    public class EnrollmentRecord
    {
        public int EnrollmentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string State { get; set; }
        public DateTime CreatedUtc { get; set; }
    }
}