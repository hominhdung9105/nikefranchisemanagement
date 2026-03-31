using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Shared.Common.Exceptions;

namespace Franchise.Infrastructure.Services
{
    public class PdfGeneratorService : IPdfGeneratorService
    {
        private readonly IFranchiseContractRepository _contractRepo;
        private readonly IFranchiseeRepository _franchiseeRepo;
        private readonly IFranchiseApplicationRepository _applicationRepo;
        private readonly ISiteInspectionRepository _siteInspectionRepo;

        public PdfGeneratorService(
            IFranchiseContractRepository contractRepo,
            IFranchiseeRepository franchiseeRepo,
            IFranchiseApplicationRepository applicationRepo,
            ISiteInspectionRepository siteInspectionRepo)
        {
            _contractRepo = contractRepo;
            _franchiseeRepo = franchiseeRepo;
            _applicationRepo = applicationRepo;
            _siteInspectionRepo = siteInspectionRepo;

            // Set QuestPDF license (Community license is free for non-commercial or small commercial use)
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<byte[]> GenerateContractPdfAsync(Guid contractId)
        {
            // Gather all data needed for PDF
            var data = await GatherContractDataAsync(contractId);

            // Generate PDF using QuestPDF
            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    page.Header()
                        .Height(100)
                        .Background(Colors.Grey.Lighten3)
                        .Padding(20)
                        .Column(column =>
                        {
                            column.Item().AlignCenter().Text("NIKE FRANCHISE CONTRACT").FontSize(20).Bold();
                            column.Item().AlignCenter().Text($"Contract Code: {data.ContractCode}").FontSize(12).SemiBold();
                            column.Item().AlignCenter().Text($"Date: {data.CreatedDate:dd/MM/yyyy}").FontSize(10);
                        });

                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            column.Spacing(15);

                            // Section 1: Contract Information
                            column.Item().Element(c => ComposeContractInfo(c, data));

                            // Section 2: Franchisee Information
                            column.Item().Element(c => ComposeFranchiseeInfo(c, data));

                            // Section 3: Site Inspection Details
                            if (data.InspectionAddress != null)
                            {
                                column.Item().Element(c => ComposeSiteInspectionInfo(c, data));
                            }

                            // Section 4: Package Details
                            column.Item().Element(c => ComposePackageInfo(c, data));

                            // Section 5: Terms and Conditions
                            column.Item().Element(ComposeTermsAndConditions);

                            // Section 6: Signature Section
                            column.Item().PaddingTop(30).Element(ComposeSignatureSection);
                        });

                    page.Footer()
                        .Height(50)
                        .Background(Colors.Grey.Lighten4)
                        .AlignCenter()
                        .AlignMiddle()
                        .Text(text =>
                        {
                            text.Span("Page ");
                            text.CurrentPageNumber();
                            text.Span(" of ");
                            text.TotalPages();
                            text.Span(" | Nike Franchise Management System");
                        });
                });
            }).GeneratePdf();

            return ContractSigningMetadata.EmbedHiddenPdfProof(pdfBytes, data.HiddenPdfProof);
        }

        private async Task<ContractPdfData> GatherContractDataAsync(Guid contractId)
        {
            var contract = await _contractRepo.GetContractByIdAsync(contractId);
            if (contract == null)
                throw new ApiException(ResponseError.ContractNotFound);

            var franchisee = await _franchiseeRepo.GetFranchiseeByIdAsync(contract.FranchiseeId);
            if (franchisee == null)
                throw new ApiException(ResponseError.FranchiseeNotFound);

            var application = await _applicationRepo.GetApplicationByIdAsync(franchisee.ApplicationId);
            if (application == null)
                throw new ApiException(ResponseError.ApplicationNotFound);

            // Get site inspection if exists
            var inspection = await _siteInspectionRepo.GetByApplicationIdAsync(franchisee.ApplicationId);

            // Get package info from PackageSelection
            var packageSelection = contract.PackageSelection;

            return new ContractPdfData
            {
                ContractId = contract.Id,
                ContractCode = contract.Code,
                CreatedDate = contract.CreatedAt,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                DurationMonths = contract.DurationMonths,
                RoyaltyRate = contract.RoyaltyRate,
                Region = contract.Region,

                FranchiseeFullName = franchisee.FullName,
                FranchiseeEmail = franchisee.Email,
                FranchiseePhone = franchisee.PhoneNumber,
                FranchiseeNationalId = franchisee.NationalId,

                ApplicationCode = application.Code,
                PreferredRegion = application.PreferredRegion,
                BusinessExperience = application.BusinessExperience,
                ExpectedCapital = application.ExpectedCapital,

                InspectionAddress = inspection?.AddressLine,
                InspectionCity = inspection?.City,
                InspectionArea = inspection?.Area,
                InspectionFrontWidth = inspection?.FrontWidth,
                IsOwnedByApplicant = inspection?.IsOwnedByApplicant,
                MonthlyRent = inspection?.MonthlyRent,
                InspectionDate = inspection?.InspectionDate,

                PackageName = packageSelection?.Package?.Name ?? "N/A",
                PackageFranchiseFee = packageSelection?.Package?.FranchiseFee ?? 0,
                PackageDescription = packageSelection?.Package?.Description,
                SigningTokenId = contract.SigningTokenId,
                OriginalPdfFingerprint = contract.OriginalPdfFingerprint ?? string.Empty,
                HiddenPdfProof = ContractSigningMetadata.BuildHiddenPdfProof(
                    contract.Id,
                    contract.SigningTokenId,
                    contract.OriginalPdfFingerprint ?? string.Empty,
                    contract.Code)
            };
        }

        private void ComposeContractInfo(IContainer container, ContractPdfData data)
        {
            container.Padding(10).Border(1).BorderColor(Colors.Grey.Medium).Column(column =>
            {
                column.Item().Text("1. CONTRACT INFORMATION").FontSize(14).Bold().FontColor(Colors.Blue.Darken2);
                column.Item().PaddingTop(10).Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text($"Contract Code: {data.ContractCode}").SemiBold();
                        col.Item().Text($"Region: {data.Region}");
                        col.Item().Text($"Start Date: {data.StartDate:dd/MM/yyyy}");
                    });
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text($"Duration: {data.DurationMonths} months").SemiBold();
                        col.Item().Text($"End Date: {data.EndDate:dd/MM/yyyy}");
                        col.Item().Text($"Royalty Rate: {data.RoyaltyRate}%").SemiBold().FontColor(Colors.Red.Darken1);
                    });
                });
            });
        }

        private void ComposeFranchiseeInfo(IContainer container, ContractPdfData data)
        {
            container.Padding(10).Border(1).BorderColor(Colors.Grey.Medium).Column(column =>
            {
                column.Item().Text("2. FRANCHISEE INFORMATION").FontSize(14).Bold().FontColor(Colors.Blue.Darken2);
                column.Item().PaddingTop(10).Column(col =>
                {
                    col.Item().Text($"Full Name: {data.FranchiseeFullName}").SemiBold();
                    col.Item().Text($"National ID: {data.FranchiseeNationalId}");
                    col.Item().Text($"Email: {data.FranchiseeEmail}");
                    col.Item().Text($"Phone: {data.FranchiseePhone}");
                    col.Item().PaddingTop(5).Text($"Application Code: {data.ApplicationCode}").FontSize(10).Italic();
                    if (!string.IsNullOrEmpty(data.BusinessExperience))
                    {
                        col.Item().Text($"Business Experience: {data.BusinessExperience}").FontSize(10);
                    }
                    col.Item().Text($"Expected Capital: {data.ExpectedCapital:N0} VND").FontSize(10);
                });
            });
        }

        private void ComposeSiteInspectionInfo(IContainer container, ContractPdfData data)
        {
            container.Padding(10).Border(1).BorderColor(Colors.Grey.Medium).Column(column =>
            {
                column.Item().Text("3. SITE INSPECTION DETAILS").FontSize(14).Bold().FontColor(Colors.Blue.Darken2);
                column.Item().PaddingTop(10).Column(col =>
                {
                    col.Item().Text($"Inspection Date: {data.InspectionDate:dd/MM/yyyy}").SemiBold();
                    col.Item().Text($"Address: {data.InspectionAddress}");
                    col.Item().Text($"City: {data.InspectionCity}");
                    col.Item().Text($"Area: {data.InspectionArea:N2} m²");
                    if (data.InspectionFrontWidth.HasValue)
                    {
                        col.Item().Text($"Front Width: {data.InspectionFrontWidth:N2} m");
                    }
                    col.Item().Text($"Property Ownership: {(data.IsOwnedByApplicant == true ? "Owned" : "Rented")}");
                    if (data.MonthlyRent.HasValue && data.MonthlyRent > 0)
                    {
                        col.Item().Text($"Monthly Rent: {data.MonthlyRent:N0} VND");
                    }
                });
            });
        }

        private void ComposePackageInfo(IContainer container, ContractPdfData data)
        {
            container.Padding(10).Border(1).BorderColor(Colors.Grey.Medium).Column(column =>
            {
                column.Item().Text("4. FRANCHISE PACKAGE").FontSize(14).Bold().FontColor(Colors.Blue.Darken2);
                column.Item().PaddingTop(10).Column(col =>
                {
                    col.Item().Text($"Package Name: {data.PackageName}").SemiBold();
                    col.Item().Text($"Franchise Fee: {data.PackageFranchiseFee:N0} VND").FontColor(Colors.Green.Darken2).SemiBold();
                    if (!string.IsNullOrEmpty(data.PackageDescription))
                    {
                        col.Item().PaddingTop(5).Text($"Description: {data.PackageDescription}").FontSize(10);
                    }
                });
            });
        }

        private void ComposeTermsAndConditions(IContainer container)
        {
            container.Padding(10).Border(1).BorderColor(Colors.Grey.Medium).Column(column =>
            {
                column.Item().Text("5. TERMS AND CONDITIONS").FontSize(14).Bold().FontColor(Colors.Blue.Darken2);
                column.Item().PaddingTop(10).Column(col =>
                {
                    col.Item().Text("1. The Franchisee agrees to operate the franchise in accordance with Nike's brand standards.");
                    col.Item().Text("2. Monthly royalty payments must be made by the 5th of each month.");
                    col.Item().Text("3. The Franchisee must maintain minimum inventory levels as specified by Nike.");
                    col.Item().Text("4. All marketing materials must be approved by Nike before use.");
                    col.Item().Text("5. The Franchisee may not sublease or transfer the franchise without written consent.");
                    col.Item().Text("6. This contract may be terminated by either party with 90 days written notice.");
                    col.Item().Text("7. Any disputes will be resolved through arbitration in accordance with Vietnamese law.");
                });
            });
        }

        private void ComposeSignatureSection(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Padding(10).Column(column =>
                {
                    column.Item().Text("FRANCHISEE SIGNATURE").FontSize(12).Bold();
                    column.Item().PaddingTop(50).LineHorizontal(1).LineColor(Colors.Grey.Medium);
                    column.Item().AlignCenter().Text("Signature & Date");
                });

                row.RelativeItem().Padding(10).Column(column =>
                {
                    column.Item().Text("NIKE REPRESENTATIVE").FontSize(12).Bold();
                    column.Item().PaddingTop(50).LineHorizontal(1).LineColor(Colors.Grey.Medium);
                    column.Item().AlignCenter().Text("Signature & Date");
                });
            });
        }
    }
}
