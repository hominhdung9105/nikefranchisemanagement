using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupplyRequest.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SupplyRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StoreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequesterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    ApprovedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RejectedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RejectReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplyRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SupplyRequestItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductVariantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestedQuantity = table.Column<int>(type: "int", nullable: false),
                    ApprovedQuantity = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplyRequestItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplyRequestItems_SupplyRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "SupplyRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SupplyRequestItems_ProductVariantId",
                table: "SupplyRequestItems",
                column: "ProductVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyRequestItems_RequestId",
                table: "SupplyRequestItems",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyRequests_Code",
                table: "SupplyRequests",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplyRequests_RequestedAt",
                table: "SupplyRequests",
                column: "RequestedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyRequests_RequesterId",
                table: "SupplyRequests",
                column: "RequesterId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyRequests_Status",
                table: "SupplyRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyRequests_StoreId",
                table: "SupplyRequests",
                column: "StoreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SupplyRequestItems");

            migrationBuilder.DropTable(
                name: "SupplyRequests");
        }
    }
}
