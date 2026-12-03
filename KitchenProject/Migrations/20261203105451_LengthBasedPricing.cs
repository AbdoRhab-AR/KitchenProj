using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KitchenProject.Migrations
{
    /// <inheritdoc />
    public partial class LengthBasedPricing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Length",
                table: "QuoteItems",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseLength",
                table: "Items",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ExtraMeterPrice",
                table: "Items",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000001"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000002"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000003"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000004"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000005"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000006"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000007"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000008"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000009"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000010"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000011"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000012"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000013"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000014"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000015"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000016"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000017"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000018"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000019"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000020"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000021"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000022"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000023"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000024"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000025"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000026"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000027"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000028"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000029"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000030"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000031"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000032"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000033"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000034"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000035"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000036"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000037"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000038"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000039"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000040"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000041"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000042"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000043"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000044"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000045"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000046"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000047"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000048"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000049"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000050"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000051"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000052"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000053"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000054"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000055"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000056"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000057"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000058"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000059"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000060"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000061"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000062"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000063"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000064"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000065"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000066"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000067"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000068"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000069"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000070"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000071"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000072"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000073"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000074"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000075"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000076"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000077"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000078"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000079"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000080"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000081"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000082"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000083"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000084"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000085"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000086"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000087"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000088"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000089"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000090"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000091"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000092"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000093"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000094"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000095"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000096"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000097"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000098"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000099"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000100"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000101"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000102"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000103"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000104"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000105"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000106"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000107"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000108"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000109"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000110"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000111"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000112"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000113"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000114"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000115"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000116"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000117"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000118"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000119"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000120"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000121"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000122"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000123"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000124"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000125"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000126"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000127"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000128"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000129"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000130"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000131"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000132"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000133"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000134"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000135"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-4000-8000-000000000136"),
                columns: new[] { "BaseLength", "ExtraMeterPrice" },
                values: new object[] { 0m, 0m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Length",
                table: "QuoteItems");

            migrationBuilder.DropColumn(
                name: "BaseLength",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "ExtraMeterPrice",
                table: "Items");
        }
    }
}
