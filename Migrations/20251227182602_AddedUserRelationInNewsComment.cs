using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IFJournalBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddedUserRelationInNewsComment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_NewsComments_UserIdCreation",
                table: "NewsComments",
                column: "UserIdCreation");

            migrationBuilder.CreateIndex(
                name: "IX_NewsComments_UserIdModification",
                table: "NewsComments",
                column: "UserIdModification");

            migrationBuilder.AddForeignKey(
                name: "FK_NewsComments_Users_UserIdCreation",
                table: "NewsComments",
                column: "UserIdCreation",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NewsComments_Users_UserIdModification",
                table: "NewsComments",
                column: "UserIdModification",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NewsComments_Users_UserIdCreation",
                table: "NewsComments");

            migrationBuilder.DropForeignKey(
                name: "FK_NewsComments_Users_UserIdModification",
                table: "NewsComments");

            migrationBuilder.DropIndex(
                name: "IX_NewsComments_UserIdCreation",
                table: "NewsComments");

            migrationBuilder.DropIndex(
                name: "IX_NewsComments_UserIdModification",
                table: "NewsComments");
        }
    }
}
