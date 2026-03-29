using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Franchise.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateConstructionProgressSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop existing foreign key and index
            migrationBuilder.DropForeignKey(
                name: "FK_ConstructionProgresses_FranchiseContracts_ContractId",
                table: "ConstructionProgresses");

            migrationBuilder.DropIndex(
                name: "IX_ConstructionProgresses_ContractId",
                table: "ConstructionProgresses");

            // Drop ContractId column
            migrationBuilder.DropColumn(
                name: "ContractId",
                table: "ConstructionProgresses");

            // Add StoreId column
            migrationBuilder.AddColumn<Guid>(
                name: "StoreId",
                table: "ConstructionProgresses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            // Create index for StoreId
            migrationBuilder.CreateIndex(
                name: "IX_ConstructionProgresses_StoreId",
                table: "ConstructionProgresses",
                column: "StoreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop StoreId index and column
            migrationBuilder.DropIndex(
                name: "IX_ConstructionProgresses_StoreId",
                table: "ConstructionProgresses");

            migrationBuilder.DropColumn(
                name: "StoreId",
                table: "ConstructionProgresses");

            // Add back ContractId column
            migrationBuilder.AddColumn<Guid>(
                name: "ContractId",
                table: "ConstructionProgresses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            // Create index for ContractId
            migrationBuilder.CreateIndex(
                name: "IX_ConstructionProgresses_ContractId",
                table: "ConstructionProgresses",
                column: "ContractId");

            // Add back foreign key
            migrationBuilder.AddForeignKey(
                name: "FK_ConstructionProgresses_FranchiseContracts_ContractId",
                table: "ConstructionProgresses",
                column: "ContractId",
                principalTable: "FranchiseContracts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
