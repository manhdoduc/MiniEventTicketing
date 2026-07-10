using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniEventTicketing.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEventAndVenueModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SeatingMapUrl",
                table: "Events");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Venues",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Venues");

            migrationBuilder.AddColumn<string>(
                name: "SeatingMapUrl",
                table: "Events",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
