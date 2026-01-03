using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IFJournalBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddedCampusIdOrGlobalInNews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CampusId",
                table: "NewsArticles",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsGlobal",
                table: "NewsArticles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_NewsArticles_CampusId",
                table: "NewsArticles",
                column: "CampusId");

            migrationBuilder.AddForeignKey(
                name: "FK_NewsArticles_Campuses_CampusId",
                table: "NewsArticles",
                column: "CampusId",
                principalTable: "Campuses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NewsArticles_Campuses_CampusId",
                table: "NewsArticles");

            migrationBuilder.DropIndex(
                name: "IX_NewsArticles_CampusId",
                table: "NewsArticles");

            migrationBuilder.DropColumn(
                name: "CampusId",
                table: "NewsArticles");

            migrationBuilder.DropColumn(
                name: "IsGlobal",
                table: "NewsArticles");
        }
    }
}
