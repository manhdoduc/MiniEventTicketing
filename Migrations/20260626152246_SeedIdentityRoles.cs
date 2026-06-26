using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniEventTicketing.Migrations
{
    /// <inheritdoc />
    public partial class SeedIdentityRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { new Guid("0114c45b-eb0a-4d57-950c-b435f395087f"), "24e38ef9-0968-4fed-bc6f-8e6b2f41420b", "Administrator", "ADMINISTRATOR" },
                    { new Guid("3ba43d62-5360-4a30-a29a-d3f2bb371cc1"), "4ebeedfc-8a96-4459-80aa-94e7c2b1fa22", "User", "USER" },
                    { new Guid("5b1f8c9e-9b3a-4c2d-9f7e-1a2b3c4d5e6f"), "d1e2f3a4-b5c6-7d8e-9f0a-1b2c3d4e5f6a", "Organizer", "ORGANIZER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("0114c45b-eb0a-4d57-950c-b435f395087f"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("3ba43d62-5360-4a30-a29a-d3f2bb371cc1"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("5b1f8c9e-9b3a-4c2d-9f7e-1a2b3c4d5e6f"));
        }
    }
}
