using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SyncInventoryModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Stores_IsActive",
                table: "Stores");

            migrationBuilder.AlterColumn<string>(
                name: "Region",
                table: "Stores",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Area",
                table: "Stores",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "ContractId",
                table: "Stores",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                table: "Stores",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<DateTime>(
                name: "StatusUpdatedAt",
                table: "Stores",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StatusUpdatedBy",
                table: "Stores",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE Stores
                SET Status = CASE
                    WHEN IsActive = 1 THEN 2
                    ELSE 4
                END
            ");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Stores");

            migrationBuilder.CreateTable(
                name: "StoreStatusHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StoreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromStatus = table.Column<byte>(type: "tinyint", nullable: true),
                    ToStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ChangedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreStatusHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StoreStatusHistories_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Stores_ContractId",
                table: "Stores",
                column: "ContractId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stores_FranchiseeId",
                table: "Stores",
                column: "FranchiseeId");

            migrationBuilder.CreateIndex(
                name: "IX_Stores_Status",
                table: "Stores",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_StoreStatusHistories_ChangedAt",
                table: "StoreStatusHistories",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_StoreStatusHistories_StoreId",
                table: "StoreStatusHistories",
                column: "StoreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StoreStatusHistories");

            migrationBuilder.DropIndex(
                name: "IX_Stores_ContractId",
                table: "Stores");

            migrationBuilder.DropIndex(
                name: "IX_Stores_FranchiseeId",
                table: "Stores");

            migrationBuilder.DropIndex(
                name: "IX_Stores_Status",
                table: "Stores");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Stores",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.Sql(@"
                UPDATE Stores
                SET IsActive = CASE
                    WHEN Status = 2 THEN 1
                    ELSE 0
                END
            ");

            migrationBuilder.DropColumn(
                name: "Area",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "ContractId",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "StatusUpdatedAt",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "StatusUpdatedBy",
                table: "Stores");

            migrationBuilder.AlterColumn<string>(
                name: "Region",
                table: "Stores",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stores_IsActive",
                table: "Stores",
                column: "IsActive");
        }
    }
}
