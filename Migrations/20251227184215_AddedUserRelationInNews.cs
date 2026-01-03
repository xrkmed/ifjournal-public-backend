using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IFJournalBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddedUserRelationInNews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_NewsArticles_UserIdCreation",
                table: "NewsArticles",
                column: "UserIdCreation");

            migrationBuilder.CreateIndex(
                name: "IX_NewsArticles_UserIdModification",
                table: "NewsArticles",
                column: "UserIdModification");

            migrationBuilder.AddForeignKey(
                name: "FK_NewsArticles_Users_UserIdCreation",
                table: "NewsArticles",
                column: "UserIdCreation",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NewsArticles_Users_UserIdModification",
                table: "NewsArticles",
                column: "UserIdModification",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NewsArticles_Users_UserIdCreation",
                table: "NewsArticles");

            migrationBuilder.DropForeignKey(
                name: "FK_NewsArticles_Users_UserIdModification",
                table: "NewsArticles");

            migrationBuilder.DropIndex(
                name: "IX_NewsArticles_UserIdCreation",
                table: "NewsArticles");

            migrationBuilder.DropIndex(
                name: "IX_NewsArticles_UserIdModification",
                table: "NewsArticles");
        }
    }
}
