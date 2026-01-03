using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IFJournalBackend.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedEventsAndNews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "NewsArticles");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "NewsArticles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "TimeDeletion",
                table: "NewsArticles",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserIdDeletion",
                table: "NewsArticles",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NewsArticles_UserIdDeletion",
                table: "NewsArticles",
                column: "UserIdDeletion");

            migrationBuilder.AddForeignKey(
                name: "FK_NewsArticles_Users_UserIdDeletion",
                table: "NewsArticles",
                column: "UserIdDeletion",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NewsArticles_Users_UserIdDeletion",
                table: "NewsArticles");

            migrationBuilder.DropIndex(
                name: "IX_NewsArticles_UserIdDeletion",
                table: "NewsArticles");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "NewsArticles");

            migrationBuilder.DropColumn(
                name: "TimeDeletion",
                table: "NewsArticles");

            migrationBuilder.DropColumn(
                name: "UserIdDeletion",
                table: "NewsArticles");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "NewsArticles",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
