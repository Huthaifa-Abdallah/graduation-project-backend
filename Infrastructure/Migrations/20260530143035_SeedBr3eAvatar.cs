using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedBr3eAvatar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Avatars",
                columns: new[] { "Id", "CreatedAt", "ImageUrl", "IsActive", "Name" },
                values: new object[] { 36, new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), "https://graduation-project-backend-j3bw.onrender.com/avatars/br3e.jpeg", true, "Br3e Owl" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Avatars",
                keyColumn: "Id",
                keyValue: 36);
        }
    }
}
