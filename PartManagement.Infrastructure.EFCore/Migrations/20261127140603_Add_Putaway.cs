using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartManagement.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class Add_Putaway : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReceivingPolicy_PutawayAfterReceipt",
                table: "Stores",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "FromZoneId",
                table: "StockMovements",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ToZoneId",
                table: "StockMovements",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "NeedsPutaway",
                table: "InventoryItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "ZoneId",
                table: "InventoryItems",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Putaways",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: false),
                    StoreId = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReceiptId = table.Column<long>(type: "bigint", nullable: true),
                    SourceType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    SourceDocumentId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    ConfirmedBy = table.Column<long>(type: "bigint", nullable: true),
                    ConfirmedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Putaways", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PutawayLines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PutawayId = table.Column<long>(type: "bigint", nullable: false),
                    InventoryItemId = table.Column<long>(type: "bigint", nullable: false),
                    PartId = table.Column<long>(type: "bigint", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    FromZoneId = table.Column<long>(type: "bigint", nullable: true),
                    ToZoneId = table.Column<long>(type: "bigint", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    UsedSystemSuggestion = table.Column<bool>(type: "bit", nullable: false),
                    SuggestedZoneId = table.Column<long>(type: "bigint", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PutawayLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PutawayLines_Putaways_PutawayId",
                        column: x => x.PutawayId,
                        principalTable: "Putaways",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_NeedsPutaway",
                table: "InventoryItems",
                column: "NeedsPutaway");

            migrationBuilder.CreateIndex(
                name: "IX_PutawayLines_InventoryItemId",
                table: "PutawayLines",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PutawayLines_PutawayId",
                table: "PutawayLines",
                column: "PutawayId");

            migrationBuilder.CreateIndex(
                name: "IX_Putaways_OrganizationId_Number",
                table: "Putaways",
                columns: new[] { "OrganizationId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Putaways_Status",
                table: "Putaways",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Putaways_StoreId",
                table: "Putaways",
                column: "StoreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PutawayLines");

            migrationBuilder.DropTable(
                name: "Putaways");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_NeedsPutaway",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "ReceivingPolicy_PutawayAfterReceipt",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "FromZoneId",
                table: "StockMovements");

            migrationBuilder.DropColumn(
                name: "ToZoneId",
                table: "StockMovements");

            migrationBuilder.DropColumn(
                name: "NeedsPutaway",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "ZoneId",
                table: "InventoryItems");
        }
    }
}
