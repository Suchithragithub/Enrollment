using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace EnrollmentApi.Infrastructure.Data.Migrations
{
    /// <summary>
    /// Represents the initial migration for creating the database schema.
    /// </summary>
    public partial class InitialCreate : Migration
    {
        /// <summary>
        /// Builds the operations to apply the migration.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Enrollment",
                columns: table => new
                {
                    EnrollmentId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(maxLength: 50, nullable: false),
                    LastName = table.Column<string>(maxLength: 50, nullable: false),
                    DOB = table.Column<DateTime>(nullable: false),
                    State = table.Column<string>(maxLength: 2, nullable: false),
                    CreatedUtc = table.Column<DateTime>(nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollment", x => x.EnrollmentId);
                });
        }

        /// <summary>
        /// Builds the operations to revert the migration.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder.</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Enrollment");
        }
    }
}