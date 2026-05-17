using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeVoteUserToReaderProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommentVotes_Users_VoterUserId",
                table: "CommentVotes");

            migrationBuilder.RenameColumn(
                name: "VoterUserId",
                table: "CommentVotes",
                newName: "ReaderProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_CommentVotes_VoterUserId",
                table: "CommentVotes",
                newName: "IX_CommentVotes_ReaderProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_CommentVotes_CommentId_VoterUserId",
                table: "CommentVotes",
                newName: "IX_CommentVotes_CommentId_ReaderProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_CommentVotes_ReaderProfiles_ReaderProfileId",
                table: "CommentVotes",
                column: "ReaderProfileId",
                principalTable: "ReaderProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommentVotes_ReaderProfiles_ReaderProfileId",
                table: "CommentVotes");

            migrationBuilder.RenameColumn(
                name: "ReaderProfileId",
                table: "CommentVotes",
                newName: "VoterUserId");

            migrationBuilder.RenameIndex(
                name: "IX_CommentVotes_ReaderProfileId",
                table: "CommentVotes",
                newName: "IX_CommentVotes_VoterUserId");

            migrationBuilder.RenameIndex(
                name: "IX_CommentVotes_CommentId_ReaderProfileId",
                table: "CommentVotes",
                newName: "IX_CommentVotes_CommentId_VoterUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CommentVotes_Users_VoterUserId",
                table: "CommentVotes",
                column: "VoterUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
