using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartManagement.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class Part_Phase1_Storage_Applicability : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasShelfLife",
                table: "Parts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEsdSensitive",
                table: "Parts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsHazardous",
                table: "Parts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "VolumeM3",
                table: "Parts",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PartApplicabilities",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartId = table.Column<long>(type: "bigint", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    AircraftTypeId = table.Column<long>(type: "bigint", nullable: true),
                    AircraftModelId = table.Column<long>(type: "bigint", nullable: true),
                    AircraftRegisterId = table.Column<long>(type: "bigint", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartApplicabilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartApplicabilities_Parts_PartId",
                        column: x => x.PartId,
                        principalTable: "Parts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PartApplicabilities_PartId_Level_AircraftTypeId_AircraftModelId_AircraftRegisterId",
                table: "PartApplicabilities",
                columns: new[] { "PartId", "Level", "AircraftTypeId", "AircraftModelId", "AircraftRegisterId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PartApplicabilities");

            migrationBuilder.DropColumn(
                name: "HasShelfLife",
                table: "Parts");

            migrationBuilder.DropColumn(
                name: "IsEsdSensitive",
                table: "Parts");

            migrationBuilder.DropColumn(
                name: "IsHazardous",
                table: "Parts");

            migrationBuilder.DropColumn(
                name: "VolumeM3",
                table: "Parts");
        }
    }
}
