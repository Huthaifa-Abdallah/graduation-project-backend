using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ReportSystemRedesign : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Reason",
                table: "Reports");

            migrationBuilder.RenameColumn(
                name: "ResolvedAt",
                table: "Reports",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "AdminNote",
                table: "Reports",
                newName: "CustomReason");

            migrationBuilder.AddColumn<string>(
                name: "AdminFeedback",
                table: "Reports",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Reports",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReasonId",
                table: "Reports",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "ReporterRole",
                table: "Reports",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateTable(
                name: "ReportReasons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AppliesTo = table.Column<byte>(type: "tinyint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsSystemDefault = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportReasons", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ReportReasons",
                columns: new[] { "Id", "AppliesTo", "IsActive", "IsSystemDefault", "Label", "SortOrder" },
                values: new object[,]
                {
                    { 1, (byte)0, true, true, "Inappropriate / Offensive Content", 1 },
                    { 2, (byte)0, true, true, "Spam or Fake Information", 2 },
                    { 3, (byte)0, true, true, "Copyright Violation", 3 },
                    { 4, (byte)0, true, true, "Misleading Description", 4 },
                    { 5, (byte)0, true, true, "Incorrect Category or Language", 5 },
                    { 6, (byte)0, true, true, "AI Response Was Harmful or Wrong", 6 },
                    { 7, (byte)1, true, true, "Plagiarism", 1 },
                    { 8, (byte)1, true, true, "Fake Reviews or Manipulation", 2 },
                    { 9, (byte)1, true, true, "Abusive Reader Behavior", 3 },
                    { 10, (byte)1, true, true, "Incorrect Book Information", 4 },
                    { 11, (byte)1, true, true, "Platform Policy Violation", 5 },
                    { 12, (byte)2, true, true, "Other", 99 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ReasonId",
                table: "Reports",
                column: "ReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ReporterRole",
                table: "Reports",
                column: "ReporterRole");

            migrationBuilder.CreateIndex(
                name: "IX_ReportReasons_AppliesTo",
                table: "ReportReasons",
                column: "AppliesTo");

            migrationBuilder.CreateIndex(
                name: "IX_ReportReasons_IsActive",
                table: "ReportReasons",
                column: "IsActive");

            migrationBuilder.AddForeignKey(
                name: "FK_Reports_ReportReasons_ReasonId",
                table: "Reports",
                column: "ReasonId",
                principalTable: "ReportReasons",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reports_ReportReasons_ReasonId",
                table: "Reports");

            migrationBuilder.DropTable(
                name: "ReportReasons");

            migrationBuilder.DropIndex(
                name: "IX_Reports_ReasonId",
                table: "Reports");

            migrationBuilder.DropIndex(
                name: "IX_Reports_ReporterRole",
                table: "Reports");

            migrationBuilder.DropColumn(
                name: "AdminFeedback",
                table: "Reports");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Reports");

            migrationBuilder.DropColumn(
                name: "ReasonId",
                table: "Reports");

            migrationBuilder.DropColumn(
                name: "ReporterRole",
                table: "Reports");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Reports",
                newName: "ResolvedAt");

            migrationBuilder.RenameColumn(
                name: "CustomReason",
                table: "Reports",
                newName: "AdminNote");

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "Reports",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");
        }
    }
}
