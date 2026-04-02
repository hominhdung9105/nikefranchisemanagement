using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInspectorAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedInspectorAt",
                table: "Stores",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedInspectorId",
                table: "Stores",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "InspectorProfiles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    MaxActiveStores = table.Column<int>(type: "int", nullable: false, defaultValue: 5),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectorProfiles", x => x.UserId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Stores_AssignedInspectorId",
                table: "Stores",
                column: "AssignedInspectorId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectorProfiles_Region_IsActive",
                table: "InspectorProfiles",
                columns: new[] { "Region", "IsActive" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InspectorProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Stores_AssignedInspectorId",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "AssignedInspectorAt",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "AssignedInspectorId",
                table: "Stores");
        }
    }
}
