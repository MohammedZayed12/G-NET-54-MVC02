using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagement.Migrations
{
    /// <inheritdoc />
    public partial class LinkTrainerToApplicationUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TrainerApplicationUserId",
                table: "Users",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_TrainerApplicationUserId",
                table: "Users",
                column: "TrainerApplicationUserId",
                unique: true,
                filter: "[TrainerApplicationUserId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_AspNetUsers_TrainerApplicationUserId",
                table: "Users",
                column: "TrainerApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_AspNetUsers_TrainerApplicationUserId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_TrainerApplicationUserId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "TrainerApplicationUserId",
                table: "Users");
        }
    }
}
