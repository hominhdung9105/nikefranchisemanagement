using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Franchise.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddContractSigningOtpVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "SigningOtpExpiresAt",
                table: "FranchiseContracts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SigningOtpHash",
                table: "FranchiseContracts",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SigningOtpRequestedAt",
                table: "FranchiseContracts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SigningOtpVerificationExpiresAt",
                table: "FranchiseContracts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SigningOtpVerificationId",
                table: "FranchiseContracts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SigningOtpVerifiedAt",
                table: "FranchiseContracts",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SigningOtpExpiresAt",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "SigningOtpHash",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "SigningOtpRequestedAt",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "SigningOtpVerificationExpiresAt",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "SigningOtpVerificationId",
                table: "FranchiseContracts");

            migrationBuilder.DropColumn(
                name: "SigningOtpVerifiedAt",
                table: "FranchiseContracts");
        }
    }
}
