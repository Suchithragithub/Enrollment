using System;

namespace EnrollmentApi.Domain.Entities
{
    /// <summary>
    /// Represents an enrollment entity.
    /// </summary>
    public class Enrollment
    {
        /// <summary>
        /// Gets or sets the unique identifier for the enrollment.
        /// </summary>
        public int EnrollmentId { get; set; }

        /// <summary>
        /// Gets or sets the first name of the enrolled individual.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the last name of the enrolled individual.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date of birth of the enrolled individual.
        /// </summary>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Gets or sets the state of residence of the enrolled individual.
        /// </summary>
        public string State { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the UTC timestamp when the enrollment was created.
        /// </summary>
        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    }
}