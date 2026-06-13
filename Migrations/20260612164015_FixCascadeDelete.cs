using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniEventTicketing.Migrations
{
    /// <inheritdoc />
    public partial class FixCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingItems_TicketTypes_TicketTypeId",
                table: "BookingItems");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingItems_TicketTypes_TicketTypeId",
                table: "BookingItems",
                column: "TicketTypeId",
                principalTable: "TicketTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingItems_TicketTypes_TicketTypeId",
                table: "BookingItems");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingItems_TicketTypes_TicketTypeId",
                table: "BookingItems",
                column: "TicketTypeId",
                principalTable: "TicketTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
