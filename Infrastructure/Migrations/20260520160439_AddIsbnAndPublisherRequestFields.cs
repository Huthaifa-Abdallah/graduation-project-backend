using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsbnAndPublisherRequestFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AdminNotes",
                table: "PublisherRequests",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BookCategoryId",
                table: "PublisherRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BookCoverImageUrl",
                table: "PublisherRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BookEpubFileUrl",
                table: "PublisherRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BookIsbn",
                table: "PublisherRequests",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BookLanguageId",
                table: "PublisherRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BookPrice",
                table: "PublisherRequests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BookSummary",
                table: "PublisherRequests",
                type: "nvarchar(3000)",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BookTitle",
                table: "PublisherRequests",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BookTotalPages",
                table: "PublisherRequests",
                type: "int",
                nullable: true);

            // Step 1: Add Isbn as nullable so existing rows can be backfilled first
            migrationBuilder.AddColumn<string>(
                name: "Isbn",
                table: "Books",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            // Step 2: Backfill existing books with a random ISBN-13-style value
            migrationBuilder.Sql(
                @"UPDATE Books
                  SET Isbn = '978-' + RIGHT('0000000000' + CAST(ABS(CHECKSUM(NEWID())) % 10000000000 AS VARCHAR(10)), 10)
                  WHERE Isbn IS NULL OR Isbn = ''");

            // Step 3: Alter to NOT NULL now that all rows have a value
            migrationBuilder.AlterColumn<string>(
                name: "Isbn",
                table: "Books",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookCategoryId",
                table: "PublisherRequests");

            migrationBuilder.DropColumn(
                name: "BookCoverImageUrl",
                table: "PublisherRequests");

            migrationBuilder.DropColumn(
                name: "BookEpubFileUrl",
                table: "PublisherRequests");

            migrationBuilder.DropColumn(
                name: "BookIsbn",
                table: "PublisherRequests");

            migrationBuilder.DropColumn(
                name: "BookLanguageId",
                table: "PublisherRequests");

            migrationBuilder.DropColumn(
                name: "BookPrice",
                table: "PublisherRequests");

            migrationBuilder.DropColumn(
                name: "BookSummary",
                table: "PublisherRequests");

            migrationBuilder.DropColumn(
                name: "BookTitle",
                table: "PublisherRequests");

            migrationBuilder.DropColumn(
                name: "BookTotalPages",
                table: "PublisherRequests");

            migrationBuilder.DropColumn(
                name: "Isbn",
                table: "Books");

            migrationBuilder.AlterColumn<string>(
                name: "AdminNotes",
                table: "PublisherRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);
        }
    }
}
