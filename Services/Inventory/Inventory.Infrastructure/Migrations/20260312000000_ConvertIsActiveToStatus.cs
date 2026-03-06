using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ConvertIsActiveToStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the old index on IsActive
            migrationBuilder.DropIndex(
                name: "IX_Stores_IsActive",
                table: "Stores");

            // Add new Status column
            migrationBuilder.AddColumn<byte>(
                name: "Status",
                table: "Stores",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)1); // Pending

            // Migrate existing data: IsActive = true -> Active (2), IsActive = false -> Inactive (4)
            migrationBuilder.Sql(@"
                UPDATE Stores 
                SET Status = CASE 
                    WHEN IsActive = 1 THEN 2 
                    ELSE 4 
                END
            ");

            // Drop the old IsActive column
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Stores");

            // Create index on new Status column
            migrationBuilder.CreateIndex(
                name: "IX_Stores_Status",
                table: "Stores",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop the new index on Status
            migrationBuilder.DropIndex(
                name: "IX_Stores_Status",
                table: "Stores");

            // Add back IsActive column
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Stores",
                type: "bit",
                nullable: false,
                defaultValue: true);

            // Migrate data back: Active (2) -> true, everything else -> false
            migrationBuilder.Sql(@"
                UPDATE Stores 
                SET IsActive = CASE 
                    WHEN Status = 2 THEN 1 
                    ELSE 0 
                END
            ");

            // Drop the Status column
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Stores");

            // Recreate index on IsActive
            migrationBuilder.CreateIndex(
                name: "IX_Stores_IsActive",
                table: "Stores",
                column: "IsActive");
        }
    }
}
