using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KitchenProject.Migrations
{
    /// <inheritdoc />
    public partial class DropProjectEngineerUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // المصمم هو نفسه مهندس المعاينة: لا نفقد أي إسناد قديم قبل حذف العمود
            migrationBuilder.Sql("UPDATE Projects SET DesignerUserId = EngineerUserId WHERE DesignerUserId IS NULL AND EngineerUserId IS NOT NULL");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_AspNetUsers_EngineerUserId",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_EngineerUserId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "EngineerUserId",
                table: "Projects");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EngineerUserId",
                table: "Projects",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Projects_EngineerUserId",
                table: "Projects",
                column: "EngineerUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_AspNetUsers_EngineerUserId",
                table: "Projects",
                column: "EngineerUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
