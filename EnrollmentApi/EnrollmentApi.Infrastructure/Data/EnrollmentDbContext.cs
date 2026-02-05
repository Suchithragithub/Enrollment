using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Infrastructure.Data
{
    /// <summary>
    /// Represents the database context for the Enrollment API.
    /// </summary>
    public class EnrollmentDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnrollmentDbContext"/> class.
        /// </summary>
        /// <param name="options">The options to configure the context.</param>
        public EnrollmentDbContext(DbContextOptions<EnrollmentDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the Enrollments DbSet.
        /// </summary>
        public DbSet<Enrollment> Enrollments { get; set; } = null!;

        /// <summary>
        /// Configures the model for the database context.
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // modelBuilder.ApplyConfiguration(new EnrollmentConfiguration());
        }
    }

}