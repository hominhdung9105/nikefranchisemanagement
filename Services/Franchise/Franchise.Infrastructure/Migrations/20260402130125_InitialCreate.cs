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
                name: "ConstructionProgresses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StoreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StageName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    InspectorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConstructionProgresses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConsultantProfiles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaxActiveApplications = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsultantProfiles", x => x.UserId);
                });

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
                    AssignedConsultantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                name: "Franchisees",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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

            migrationBuilder.CreateTable(
                name: "FranchiseContracts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FranchiseeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PackageSelectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoyaltyRate = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    DurationMonths = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContractFileUrl = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SignedContractFileUrl = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SigningTokenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SigningTokenExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SigningTokenUsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SigningOtpHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SigningOtpExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SigningOtpRequestedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SigningOtpVerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SigningOtpVerificationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SigningOtpVerificationExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OriginalPdfHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    OriginalPdfFingerprint = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    FranchiseeSignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FranchiseeSignatureData = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    AdminSignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdminSignatureData = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SignedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RejectReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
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
                    table.ForeignKey(
                        name: "FK_FranchiseContracts_PackageSelections_PackageSelectionId",
                        column: x => x.PackageSelectionId,
                        principalTable: "PackageSelections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                name: "IX_ConstructionProgresses_InspectorId",
                table: "ConstructionProgresses",
                column: "InspectorId");

            migrationBuilder.CreateIndex(
                name: "IX_ConstructionProgresses_StoreId",
                table: "ConstructionProgresses",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultationLogs_ApplicationId",
                table: "ConsultationLogs",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultationLogs_ConsultantId",
                table: "ConsultationLogs",
                column: "ConsultantId");

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseApplications_AssignedConsultantId",
                table: "FranchiseApplications",
                column: "AssignedConsultantId");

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
                name: "IX_FranchiseApplications_Status",
                table: "FranchiseApplications",
                column: "Status");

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
                name: "IX_FranchiseContracts_PackageSelectionId",
                table: "FranchiseContracts",
                column: "PackageSelectionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseContracts_SigningTokenId",
                table: "FranchiseContracts",
                column: "SigningTokenId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseContracts_Status",
                table: "FranchiseContracts",
                column: "Status");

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
                unique: true,
                filter: "[UserId] IS NOT NULL");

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
                name: "IX_RoyaltyTransactions_ContractId",
                table: "RoyaltyTransactions",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_RoyaltyTransactions_FranchiseeId_Period",
                table: "RoyaltyTransactions",
                columns: new[] { "FranchiseeId", "Period" });

            migrationBuilder.CreateIndex(
                name: "IX_SiteInspections_ApplicationId",
                table: "SiteInspections",
                column: "ApplicationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SiteInspections_Status",
                table: "SiteInspections",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConstructionProgresses");

            migrationBuilder.DropTable(
                name: "ConsultantProfiles");

            migrationBuilder.DropTable(
                name: "ConsultationLogs");

            migrationBuilder.DropTable(
                name: "RoyaltyTransactions");

            migrationBuilder.DropTable(
                name: "SiteInspections");

            migrationBuilder.DropTable(
                name: "FranchiseContracts");

            migrationBuilder.DropTable(
                name: "Franchisees");

            migrationBuilder.DropTable(
                name: "PackageSelections");

            migrationBuilder.DropTable(
                name: "FranchiseApplications");

            migrationBuilder.DropTable(
                name: "FranchisePackages");
        }
    }
}
