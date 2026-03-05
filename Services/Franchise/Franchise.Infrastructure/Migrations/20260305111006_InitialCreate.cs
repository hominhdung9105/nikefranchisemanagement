using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Franchise.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FranchiseApplications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NationalId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    BusinessExperience = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ExpectedCapital = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PreferredRegion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FranchiseApplications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Franchisees",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NationalId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Franchisees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Franchisees_FranchiseApplications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "FranchiseApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FranchiseContracts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FranchiseeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoyaltyRate = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FranchiseContracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FranchiseContracts_Franchisees_FranchiseeId",
                        column: x => x.FranchiseeId,
                        principalTable: "Franchisees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoyaltyTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FranchiseeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RoyaltyRate = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    RoyaltyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Period = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoyaltyTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoyaltyTransactions_FranchiseContracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "FranchiseContracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoyaltyTransactions_Franchisees_FranchiseeId",
                        column: x => x.FranchiseeId,
                        principalTable: "Franchisees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseApplications_Code",
                table: "FranchiseApplications",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseApplications_Email",
                table: "FranchiseApplications",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseContracts_Code",
                table: "FranchiseContracts",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseContracts_FranchiseeId",
                table: "FranchiseContracts",
                column: "FranchiseeId");

            migrationBuilder.CreateIndex(
                name: "IX_Franchisees_ApplicationId",
                table: "Franchisees",
                column: "ApplicationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Franchisees_Email",
                table: "Franchisees",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Franchisees_UserId",
                table: "Franchisees",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoyaltyTransactions_ContractId",
                table: "RoyaltyTransactions",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_RoyaltyTransactions_FranchiseeId_Period",
                table: "RoyaltyTransactions",
                columns: new[] { "FranchiseeId", "Period" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoyaltyTransactions");

            migrationBuilder.DropTable(
                name: "FranchiseContracts");

            migrationBuilder.DropTable(
                name: "Franchisees");

            migrationBuilder.DropTable(
                name: "FranchiseApplications");
        }
    }
}
