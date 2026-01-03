using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IFJournalBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddedEventProps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CampusId",
                table: "Events",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Events_CampusId",
                table: "Events",
                column: "CampusId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_UserIdCreation",
                table: "Events",
                column: "UserIdCreation");

            migrationBuilder.CreateIndex(
                name: "IX_Events_UserIdModification",
                table: "Events",
                column: "UserIdModification");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Campuses_CampusId",
                table: "Events",
                column: "CampusId",
                principalTable: "Campuses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Users_UserIdCreation",
                table: "Events",
                column: "UserIdCreation",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Users_UserIdModification",
                table: "Events",
                column: "UserIdModification",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Events_Campuses_CampusId",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_Users_UserIdCreation",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_Users_UserIdModification",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_Events_CampusId",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_Events_UserIdCreation",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_Events_UserIdModification",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "CampusId",
                table: "Events");
        }
    }
}
