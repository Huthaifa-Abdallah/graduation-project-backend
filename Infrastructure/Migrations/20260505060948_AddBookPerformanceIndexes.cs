using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBookPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Books_CreatedAt",
                table: "Books",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Books_IsPublished_ViewCount",
                table: "Books",
                columns: new[] { "IsPublished", "ViewCount" });

            migrationBuilder.CreateIndex(
                name: "IX_Books_PublishedAt",
                table: "Books",
                column: "PublishedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Books_CreatedAt",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_IsPublished_ViewCount",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_PublishedAt",
                table: "Books");
        }
    }
}
