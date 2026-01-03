using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IFJournalBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddCommunityCommunityUserCreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommunityComments_Users_UserId",
                table: "CommunityComments");

            migrationBuilder.DropIndex(
                name: "IX_CommunityComments_UserId",
                table: "CommunityComments");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "CommunityComments");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityComments_UserIdCreation",
                table: "CommunityComments",
                column: "UserIdCreation");

            migrationBuilder.AddForeignKey(
                name: "FK_CommunityComments_Users_UserIdCreation",
                table: "CommunityComments",
                column: "UserIdCreation",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommunityComments_Users_UserIdCreation",
                table: "CommunityComments");

            migrationBuilder.DropIndex(
                name: "IX_CommunityComments_UserIdCreation",
                table: "CommunityComments");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "CommunityComments",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_CommunityComments_UserId",
                table: "CommunityComments",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CommunityComments_Users_UserId",
                table: "CommunityComments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
