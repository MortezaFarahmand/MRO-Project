using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartManagement.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class Part_Create_With_CloneGlobalForOrganization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Parts_PartNumber",
                table: "Parts");

            migrationBuilder.CreateIndex(
                name: "IX_Parts_PartNumber",
                table: "Parts",
                column: "PartNumber",
                unique: true,
                filter: "[IsGlobal] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Parts_PartNumber_OwnerOrganizationId",
                table: "Parts",
                columns: new[] { "PartNumber", "OwnerOrganizationId" },
                unique: true,
                filter: "[IsGlobal] = 0 AND [OwnerOrganizationId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Parts_PartNumber",
                table: "Parts");

            migrationBuilder.DropIndex(
                name: "IX_Parts_PartNumber_OwnerOrganizationId",
                table: "Parts");

            migrationBuilder.CreateIndex(
                name: "IX_Parts_PartNumber",
                table: "Parts",
                column: "PartNumber",
                unique: true);
        }
    }
}
