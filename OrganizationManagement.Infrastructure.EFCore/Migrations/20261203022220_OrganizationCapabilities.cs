using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrganizationManagement.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class OrganizationCapabilities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            AddAudit(migrationBuilder, "ApprovalAuthorities");
            AddAudit(migrationBuilder, "OrganizationAviationCodes");
            AddAudit(migrationBuilder, "OrganizationDepartments");
            AddAudit(migrationBuilder, "OrganizationGroups");
            AddAudit(migrationBuilder, "OrganizationPictures");
            AddAudit(migrationBuilder, "OrganizationPositions");
            AddAudit(migrationBuilder, "Organizations");

            migrationBuilder.AddColumn<bool>(name: "HasStores", table: "Organizations", type: "bit", nullable: false, defaultValue: true);
            migrationBuilder.AddColumn<bool>(name: "HasPurchasing", table: "Organizations", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "HasPartSales", table: "Organizations", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "HasMroShop", table: "Organizations", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "HasCamo", table: "Organizations", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "HasOperator", table: "Organizations", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "HasCargo", table: "Organizations", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "HasTooling", table: "Organizations", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "HasInventoryFinance", table: "Organizations", type: "bit", nullable: false, defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "HasStores", table: "Organizations");
            migrationBuilder.DropColumn(name: "HasPurchasing", table: "Organizations");
            migrationBuilder.DropColumn(name: "HasPartSales", table: "Organizations");
            migrationBuilder.DropColumn(name: "HasMroShop", table: "Organizations");
            migrationBuilder.DropColumn(name: "HasCamo", table: "Organizations");
            migrationBuilder.DropColumn(name: "HasOperator", table: "Organizations");
            migrationBuilder.DropColumn(name: "HasCargo", table: "Organizations");
            migrationBuilder.DropColumn(name: "HasTooling", table: "Organizations");
            migrationBuilder.DropColumn(name: "HasInventoryFinance", table: "Organizations");

            DropAudit(migrationBuilder, "Organizations");
            DropAudit(migrationBuilder, "OrganizationPositions");
            DropAudit(migrationBuilder, "OrganizationPictures");
            DropAudit(migrationBuilder, "OrganizationGroups");
            DropAudit(migrationBuilder, "OrganizationDepartments");
            DropAudit(migrationBuilder, "OrganizationAviationCodes");
            DropAudit(migrationBuilder, "ApprovalAuthorities");
        }

        private static void AddAudit(MigrationBuilder migrationBuilder, string table)
        {
            migrationBuilder.AddColumn<long>(name: "CreatedBy", table: table, type: "bigint", nullable: true);
            migrationBuilder.AddColumn<bool>(name: "IsDeleted", table: table, type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<DateTime>(name: "ModifiedAt", table: table, type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<long>(name: "ModifiedBy", table: table, type: "bigint", nullable: true);
        }

        private static void DropAudit(MigrationBuilder migrationBuilder, string table)
        {
            migrationBuilder.DropColumn(name: "CreatedBy", table: table);
            migrationBuilder.DropColumn(name: "IsDeleted", table: table);
            migrationBuilder.DropColumn(name: "ModifiedAt", table: table);
            migrationBuilder.DropColumn(name: "ModifiedBy", table: table);
        }
    }
}
