using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventManagement.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261129161226_AddBookingStatus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsCancelled",
            table: "Bookings");

        migrationBuilder.AddColumn<string>(
            name: "Status",
            table: "Bookings",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Status",
            table: "Bookings");

        migrationBuilder.AddColumn<bool>(
            name: "IsCancelled",
            table: "Bookings",
            type: "bit",
            nullable: false,
            defaultValue: false);
    }
}
