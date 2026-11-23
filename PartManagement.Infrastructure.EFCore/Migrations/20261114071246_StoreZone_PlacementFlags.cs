using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartManagement.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class StoreZone_PlacementFlags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AllowsHazardous",
                table: "StoreZones",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "DefaultStockTypeId",
                table: "StoreZones",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SupportsEsd",
                table: "StoreZones",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SupportsShelfLife",
                table: "StoreZones",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllowsHazardous",
                table: "StoreZones");

            migrationBuilder.DropColumn(
                name: "DefaultStockTypeId",
                table: "StoreZones");

            migrationBuilder.DropColumn(
                name: "SupportsEsd",
                table: "StoreZones");

            migrationBuilder.DropColumn(
                name: "SupportsShelfLife",
                table: "StoreZones");
        }
    }
}
