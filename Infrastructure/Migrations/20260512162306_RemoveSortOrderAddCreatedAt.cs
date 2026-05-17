using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSortOrderAddCreatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "ReportReasons");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ReportReasons",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 1, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 2, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 3, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 4, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 5, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 6, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 7, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 8, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 9, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 10, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 11, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 12, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ReportReasons");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "ReportReasons",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 1,
                column: "SortOrder",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 2,
                column: "SortOrder",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 3,
                column: "SortOrder",
                value: 3);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 4,
                column: "SortOrder",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 5,
                column: "SortOrder",
                value: 5);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 6,
                column: "SortOrder",
                value: 6);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 7,
                column: "SortOrder",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 8,
                column: "SortOrder",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 9,
                column: "SortOrder",
                value: 3);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 10,
                column: "SortOrder",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 11,
                column: "SortOrder",
                value: 5);

            migrationBuilder.UpdateData(
                table: "ReportReasons",
                keyColumn: "Id",
                keyValue: 12,
                column: "SortOrder",
                value: 99);
        }
    }
}
