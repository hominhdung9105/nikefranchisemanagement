using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Franchise.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MakeFranchiseeUserIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Franchisees_UserId",
                table: "Franchisees");

            migrationBuilder.Sql(@"
                UPDATE [Franchisees]
                SET [UserId] = NULL
                WHERE [UserId] = '00000000-0000-0000-0000-000000000000';
            ");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "Franchisees",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_Franchisees_UserId",
                table: "Franchisees",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Franchisees_UserId",
                table: "Franchisees");

            migrationBuilder.Sql(@"
                UPDATE [Franchisees]
                SET [UserId] = '00000000-0000-0000-0000-000000000000'
                WHERE [UserId] IS NULL;
            ");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "Franchisees",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Franchisees_UserId",
                table: "Franchisees",
                column: "UserId",
                unique: true);
        }
    }
}
