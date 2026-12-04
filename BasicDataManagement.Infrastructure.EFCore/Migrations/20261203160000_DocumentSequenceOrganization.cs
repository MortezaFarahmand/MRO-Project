using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using BasicDataManagement.Infrastructure.EFCore;

#nullable disable

namespace BasicDataManagement.Infrastructure.EFCore.Migrations
{
    [DbContext(typeof(BasicDataContext))]
    [Migration("20261203160000_DocumentSequenceOrganization")]
    public partial class DocumentSequenceOrganization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OrganizationId",
                table: "DocumentSequences",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.DropIndex(
                name: "IX_DocumentSequences_DocumentType_Year_BaseId",
                table: "DocumentSequences");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentSequences_DocumentType_Year_OrganizationId",
                table: "DocumentSequences",
                columns: new[] { "DocumentType", "Year", "OrganizationId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DocumentSequences_DocumentType_Year_OrganizationId",
                table: "DocumentSequences");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentSequences_DocumentType_Year_BaseId",
                table: "DocumentSequences",
                columns: new[] { "DocumentType", "Year", "BaseId" },
                unique: true,
                filter: "[BaseId] IS NOT NULL");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "DocumentSequences");
        }
    }
}
