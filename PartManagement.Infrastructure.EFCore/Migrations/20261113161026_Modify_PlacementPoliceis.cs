using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartManagement.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class Modify_PlacementPoliceis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Placement_Mode",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "Placement_UseAircraftModel",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "Placement_UseAta",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "Placement_UseEnvClass",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "Placement_UseKeyword",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "Placement_UseLocationKind",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "Placement_UsePartPhysical",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "Placement_UseStockType",
                table: "Stores");

            migrationBuilder.CreateTable(
                name: "StorePlacementCriteria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CriterionType = table.Column<int>(type: "int", nullable: false),
                    Enforcement = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    StoreId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StorePlacementCriteria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StorePlacementCriteria_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StorePlacementCriteria_StoreId_CriterionType",
                table: "StorePlacementCriteria",
                columns: new[] { "StoreId", "CriterionType" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StorePlacementCriteria");

            migrationBuilder.AddColumn<int>(
                name: "Placement_Mode",
                table: "Stores",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "Placement_UseAircraftModel",
                table: "Stores",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Placement_UseAta",
                table: "Stores",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Placement_UseEnvClass",
                table: "Stores",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Placement_UseKeyword",
                table: "Stores",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Placement_UseLocationKind",
                table: "Stores",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Placement_UsePartPhysical",
                table: "Stores",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Placement_UseStockType",
                table: "Stores",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
