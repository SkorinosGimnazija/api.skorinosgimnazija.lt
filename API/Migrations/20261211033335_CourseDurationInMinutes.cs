using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations;

/// <inheritdoc />
public partial class _20261211033335_CourseDurationInMinutes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "DurationInHours",
            table: "Courses",
            newName: "DurationInMinutes");

        migrationBuilder.Sql("""
            ALTER TABLE "Courses" ALTER COLUMN "DurationInMinutes" TYPE integer
            USING ROUND("DurationInMinutes" * 60)::integer;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Courses" ALTER COLUMN "DurationInMinutes" TYPE numeric(10,2)
            USING ROUND("DurationInMinutes"::numeric / 60, 2);
            """);

        migrationBuilder.RenameColumn(
            name: "DurationInMinutes",
            table: "Courses",
            newName: "DurationInHours");
    }
}
