using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KitchenProject.Migrations
{
    /// <inheritdoc />
    public partial class DesignPackagesVisitFeeAndConfirmation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ConfirmationNote",
                table: "SiteVisits",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CustomerConfirmedAt",
                table: "SiteVisits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomerConfirmedBy",
                table: "SiteVisits",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DesignPackageId",
                table: "Projects",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VisitFee",
                table: "Projects",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsVisitFee",
                table: "CustomerPayments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "DesignPackages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DesignPackages", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Projects_DesignPackageId",
                table: "Projects",
                column: "DesignPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_DesignPackages_DesignPackageId",
                table: "Projects",
                column: "DesignPackageId",
                principalTable: "DesignPackages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // مهندس المعاينة هو نفسه المصمم:
            // 1) حسابات المهندسين الحالية تتحول لدور المصمم / مهندس المعاينة
            migrationBuilder.Sql(@"
DECLARE @eng nvarchar(450) = '2f1d6c3a-0b7e-4a51-9d0e-1a2b3c4d5e03';
DECLARE @des nvarchar(450) = '2f1d6c3a-0b7e-4a51-9d0e-1a2b3c4d5e04';
DELETE FROM AspNetUserRoles WHERE RoleId = @eng AND UserId IN (SELECT UserId FROM AspNetUserRoles WHERE RoleId = @des);
UPDATE AspNetUserRoles SET RoleId = @des WHERE RoleId = @eng;");

            // 2) في كل مشروع يصبح المصمم ومهندس المعاينة شخصاً واحداً
            migrationBuilder.Sql(@"
UPDATE Projects SET DesignerUserId = COALESCE(DesignerUserId, EngineerUserId);
UPDATE Projects SET EngineerUserId = DesignerUserId;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_DesignPackages_DesignPackageId",
                table: "Projects");

            migrationBuilder.DropTable(
                name: "DesignPackages");

            migrationBuilder.DropIndex(
                name: "IX_Projects_DesignPackageId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ConfirmationNote",
                table: "SiteVisits");

            migrationBuilder.DropColumn(
                name: "CustomerConfirmedAt",
                table: "SiteVisits");

            migrationBuilder.DropColumn(
                name: "CustomerConfirmedBy",
                table: "SiteVisits");

            migrationBuilder.DropColumn(
                name: "DesignPackageId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "VisitFee",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "IsVisitFee",
                table: "CustomerPayments");
        }
    }
}
