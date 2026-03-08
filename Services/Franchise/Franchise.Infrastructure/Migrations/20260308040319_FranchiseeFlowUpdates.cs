using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Franchise.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FranchiseeFlowUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SignedAt",
                table: "FranchiseContracts",
                newName: "FranchiseeSignedAt");

            migrationBuilder.AddColumn<string>(
                name: "AdminSignatureData",
                table: "FranchiseContracts",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AdminSignedAt",
                table: "FranchiseContracts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContractFileUrl",
                table: "FranchiseContracts",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DurationMonths",
                table: "FranchiseContracts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "FranchiseeSignatureData",
                table: "FranchiseContracts",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PackageSelectionId",
                table: "FranchiseContracts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RejectReason",
                table: "FranchiseContracts",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SignedBy",
                table: "FranchiseContracts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedAt",
                table: "FranchiseApplications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedConsultantId",
                table: "FranchiseApplications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ConsultationLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsultantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContactMethod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AppointmentLocation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NextAction = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsultationLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsultationLogs_FranchiseApplications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "FranchiseApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FranchisePackages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    MinArea = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MinCapital = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FranchiseFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RoyaltyRate = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    ContractDurationMonths = table.Column<int>(type: "int", nullable: false),
                    AllowedRegions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, defaultValue: "[]"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FranchisePackages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiteInspections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InspectionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    AddressLine = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Region = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Area = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    FrontWidth = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    IsOwnedByApplicant = table.Column<bool>(type: "bit", nullable: false),
                    MonthlyRent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Images = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false, defaultValue: "[]"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdminReviewNote = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    InspectedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteInspections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteInspections_FranchiseApplications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "FranchiseApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PackageSelections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProposedRoyaltyRate = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    ProposedDurationMonths = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SelectedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SelectedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageSelections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackageSelections_FranchiseApplications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "FranchiseApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PackageSelections_FranchisePackages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "FranchisePackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseContracts_PackageSelectionId",
                table: "FranchiseContracts",
                column: "PackageSelectionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseContracts_Status",
                table: "FranchiseContracts",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseApplications_AssignedConsultantId",
                table: "FranchiseApplications",
                column: "AssignedConsultantId");

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseApplications_Status",
                table: "FranchiseApplications",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultationLogs_ApplicationId",
                table: "ConsultationLogs",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultationLogs_ConsultantId",
                table: "ConsultationLogs",
                column: "ConsultantId");

            migrationBuilder.CreateIndex(
                name: "IX_FranchisePackages_IsActive",
                table: "FranchisePackages",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_FranchisePackages_Name",
                table: "FranchisePackages",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackageSelections_ApplicationId",
                table: "PackageSelections",
                column: "ApplicationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackageSelections_PackageId",
                table: "PackageSelections",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteInspections_ApplicationId",
                table: "SiteInspections",
                column: "ApplicationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SiteInspections_Status",
                table: "SiteInspections",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_FranchiseContracts_PackageSelections_PackageSelectionId",
                table: "FranchiseContracts",
                column: "PackageSelectionId",
                principalTable: "PackageSelections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FranchiseContracts_PackageSelections_PackageSelectionId",
                table: "FranchiseContracts");

            migrationBuilder.DropTable(
                name: "ConsultationLogs");

            migrationBuilder.DropTable(
                name: "PackageSelections");

            migrationBuilder.DropTable(
                name: "SiteInspections");

            migrationBuilder.DropTable(
                name: "FranchisePackages");

            migrationBuilder.DropIndex(
                name: "IX_FranchiseContracts_PackageSelectionId",
                table: "FranchiseContracts");

            migrationBuilder.DropIndex(
                name: "IX_FranchiseContracts_Status",
                table: "FranchiseContracts");

            migrationBuilder.DropIndex(
                name: "IX_FranchiseApplications_AssignedConsultantId",
                table: "FranchiseApplications");

            migrationBuilder.DropIndex(
                name: "IX_FranchiseApplications_Status",
                table: "FranchiseApplications");

            migrationBuilder.DropColumn(
                name: "AdminSignatureData",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "AdminSignedAt",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "ContractFileUrl",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "DurationMonths",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "FranchiseeSignatureData",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "PackageSelectionId",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "RejectReason",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "SignedBy",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "AssignedAt",
                table: "FranchiseApplications");

            migrationBuilder.DropColumn(
                name: "AssignedConsultantId",
                table: "FranchiseApplications");

            migrationBuilder.RenameColumn(
                name: "FranchiseeSignedAt",
                table: "FranchiseContracts",
                newName: "SignedAt");
        }
    }
}
