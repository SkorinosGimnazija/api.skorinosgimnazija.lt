using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations;

/// <inheritdoc />
public partial class _20261208074803_CourseHoursToDecimal : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "DurationInHours",
            table: "Courses",
            type: "numeric(10,2)",
            precision: 10,
            scale: 2,
            nullable: false,
            oldClrType: typeof(double),
            oldType: "double precision");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<double>(
            name: "DurationInHours",
            table: "Courses",
            type: "double precision",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "numeric(10,2)",
            oldPrecision: 10,
            oldScale: 2);
    }
}
