using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Franchise.Infrastructure.Persistence
{
    /// <summary>
    /// DataSeeder: 3 packages, 50 applications, 10 franchisees, 10 package selections,
    /// 10 contracts, 50 consultation logs, 10 site inspections, 60 royalty transactions
    /// </summary>
    public class DataSeeder
    {
        private readonly FranchiseDbContext _context;

        private static readonly Guid TestAdminUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        private static readonly Guid TestConsultantUserId = Guid.Parse("00000000-0000-0000-0000-000000000006");

        private static readonly Guid BasicPackageId = Guid.Parse("70000000-0000-0000-0000-000000000001");
        private static readonly Guid StandardPackageId = Guid.Parse("70000000-0000-0000-0000-000000000002");
        private static readonly Guid PremiumPackageId = Guid.Parse("70000000-0000-0000-0000-000000000003");

        private static readonly Guid[] FranchiseeIds = Enumerable.Range(1, 10)
            .Select(i => Guid.Parse($"40000000-0000-0000-0000-{i:D12}")).ToArray();

        private static readonly Guid[] ApplicationIds = Enumerable.Range(1, 50)
            .Select(i => Guid.Parse($"50000000-0000-0000-0000-{i:D12}")).ToArray();

        private static readonly Guid[] PackageSelectionIds = Enumerable.Range(1, 10)
            .Select(i => Guid.Parse($"80000000-0000-0000-0000-{i:D12}")).ToArray();

        private static readonly Guid[] ContractIds = Enumerable.Range(1, 10)
            .Select(i => Guid.Parse($"60000000-0000-0000-0000-{i:D12}")).ToArray();

        private static readonly Guid[] FranchiseeUserIds = Enumerable.Range(11, 10)
            .Select(i => Guid.Parse($"00000000-0000-0000-0000-{i:D12}")).ToArray();

        private static readonly string[] Regions = { "South", "Central", "North" };

        private static readonly (string Name, string Email, string Phone, string NID, string Address, string Experience, decimal Capital)[] ApplicantData =
        {
            ("Nguyen Van A", "franchisee@test.local", "+84-901-111-111", "001099012345", "123 Le Loi, Q1, HCM", "5 years retail fashion", 500_000_000m),
            ("Tran Thi B", "tranthib@email.com", "+84-902-222-222", "001099054321", "456 Tran Hung Dao, Da Nang", "3 years shoe store manager", 300_000_000m),
            ("Le Van C", "levanc@email.com", "+84-903-333-333", "001099067890", "789 Hang Bai, Hanoi", "2 years sportswear distribution", 400_000_000m),
            ("Pham Thi D", "phamthid@email.com", "+84-904-444-444", "001099098765", "321 Nguyen Trai, Can Tho", "4 years retail management", 450_000_000m),
            ("Hoang Van E", "hoangvane@email.com", "+84-905-555-555", "001099111111", "567 Le Thanh Ton, HCM", "6 years fashion retail", 600_000_000m),
            ("Vo Thi F", "vothif@email.com", "+84-906-666-666", "001099222222", "890 Nguyen Hue, Da Nang", "4 years retail", 350_000_000m),
            ("Do Van G", "dovang@email.com", "+84-907-777-777", "001099333333", "101 Ba Trieu, Hanoi", "3 years sports retail", 420_000_000m),
            ("Bui Thi H", "buithih@email.com", "+84-908-888-888", "001099444444", "202 Tran Phu, Nha Trang", "2 years fashion", 280_000_000m),
            ("Dang Van I", "dangvani@email.com", "+84-909-999-999", "001099555555", "303 Hai Ba Trung, HCM", "7 years retail", 700_000_000m),
            ("Nguyen Thi J", "nguyenthij@email.com", "+84-910-101-010", "001099666666", "404 Le Duan, Hue", "5 years clothing", 500_000_000m),
            ("Tran Van K", "tranvank@email.com", "+84-911-111-111", "001099777777", "505 Vo Van Tan, HCM", "2 years", 310_000_000m),
            ("Le Thi L", "lethil@email.com", "+84-912-121-212", "001099888888", "606 Nguyen Van Cu, HCM", "1 year", 260_000_000m),
            ("Pham Van M", "phamvanm@email.com", "+84-913-131-313", "001099999999", "707 Le Lai, HCM", "3 years", 380_000_000m),
            ("Hoang Thi N", "hoanghthin@email.com", "+84-914-141-414", "001100010101", "808 Dien Bien Phu, HCM", "4 years", 460_000_000m),
            ("Vo Van O", "vovano@email.com", "+84-915-151-515", "001100020202", "909 Cach Mang Thang 8, HCM", "2 years", 290_000_000m),
            ("Do Thi P", "dothip@email.com", "+84-916-161-616", "001100030303", "1010 Ly Thuong Kiet, Hanoi", "5 years", 520_000_000m),
            ("Bui Van Q", "buivanq@email.com", "+84-917-171-717", "001100040404", "1111 Phan Chu Trinh, Hanoi", "3 years", 390_000_000m),
            ("Dang Thi R", "dangthir@email.com", "+84-918-181-818", "001100050505", "1212 Tran Nhan Tong, Hanoi", "4 years", 440_000_000m),
            ("Nguyen Van S", "nguyenvans@email.com", "+84-919-191-919", "001100060606", "1313 Nguyen Chi Thanh, Hanoi", "6 years", 580_000_000m),
            ("Tran Thi T", "tranthit@email.com", "+84-920-202-020", "001100070707", "1414 Giai Phong, Hanoi", "2 years", 270_000_000m),
            ("Le Van U", "levanu@email.com", "+84-921-212-121", "001100080808", "1515 Bach Dang, Da Nang", "3 years", 360_000_000m),
            ("Pham Thi V", "phamthiv@email.com", "+84-922-222-222", "001100090909", "1616 Pham Van Dong, Da Nang", "1 year", 250_000_000m),
            ("Hoang Van W", "hoangvanw@email.com", "+84-923-232-323", "001100101010", "1717 Ngo Quyen, Da Nang", "2 years", 300_000_000m),
            ("Vo Thi X", "vothix@email.com", "+84-924-242-424", "001100111111", "1818 Hung Vuong, Da Nang", "4 years", 420_000_000m),
            ("Do Van Y", "dovany@email.com", "+84-925-252-525", "001100121212", "1919 Ly Thai To, Can Tho", "3 years", 400_000_000m),
            ("Bui Thi Z", "buithiz@email.com", "+84-926-262-626", "001100131313", "2020 Hai Thuong Lan Ong, Can Tho", "5 years", 510_000_000m),
            ("Dang Van AA", "dangvanaa@email.com", "+84-927-272-727", "001100141414", "2121 Nguyen Thi Minh Khai, HCM", "4 years", 470_000_000m),
            ("Nguyen Thi BB", "nguyenthibb@email.com", "+84-928-282-828", "001100151515", "2222 Nam Ky Khoi Nghia, HCM", "6 years", 550_000_000m),
            ("Tran Van CC", "tranvancc@email.com", "+84-929-292-929", "001100161616", "2323 Nguyen Dinh Chieu, HCM", "2 years", 285_000_000m),
            ("Le Thi DD", "lethidd@email.com", "+84-930-303-030", "001100171717", "2424 Vo Thi Sau, HCM", "3 years", 375_000_000m),
            ("Pham Van EE", "phamvanee@email.com", "+84-931-313-131", "001100181818", "2525 Pasteur, HCM", "1 year", 240_000_000m),
            ("Hoang Thi FF", "hoangthiff@email.com", "+84-932-323-232", "001100191919", "2626 Ngo Gia Tu, HCM", "4 years", 450_000_000m),
            ("Vo Van GG", "vovangg@email.com", "+84-933-333-333", "001100202020", "2727 Dinh Tien Hoang, HCM", "5 years", 530_000_000m),
            ("Do Thi HH", "dothihh@email.com", "+84-934-343-434", "001100212121", "2828 Tran Van Ba, HCM", "3 years", 410_000_000m),
            ("Bui Van II", "buivanii@email.com", "+84-935-353-535", "001100222222", "2929 Xo Viet Nghe Tinh, HCM", "2 years", 310_000_000m),
            ("Dang Thi JJ", "dangthijj@email.com", "+84-936-363-636", "001100232323", "3030 Nguyen Van Linh, HCM", "6 years", 620_000_000m),
            ("Nguyen Van KK", "nguyenvankk@email.com", "+84-937-373-737", "001100242424", "3131 Nguyen Huu Tho, HCM", "4 years", 480_000_000m),
            ("Tran Thi LL", "tranthll@email.com", "+84-938-383-838", "001100252525", "3232 Tran Xuan Soan, HCM", "1 year", 255_000_000m),
            ("Le Van MM", "levanmm@email.com", "+84-939-393-939", "001100262626", "3333 Ly Chinh Thang, HCM", "3 years", 395_000_000m),
            ("Pham Thi NN", "phamthinn@email.com", "+84-940-404-040", "001100272727", "3434 Pham Ngoc Thach, HCM", "5 years", 545_000_000m),
            ("Hoang Van OO", "hoangvanoo@email.com", "+84-941-414-141", "001100282828", "3535 Nguyen Luong Bang, Hanoi", "2 years", 295_000_000m),
            ("Vo Thi PP", "vothipp@email.com", "+84-942-424-242", "001100292929", "3636 Hoang Quoc Viet, Hanoi", "4 years", 460_000_000m),
            ("Do Van QQ", "dovanqq@email.com", "+84-943-434-343", "001100303030", "3737 Thanh Xuan, Hanoi", "3 years", 420_000_000m),
            ("Bui Thi RR", "buithirr@email.com", "+84-944-444-444", "001100313131", "3838 Dong Da, Hanoi", "2 years", 330_000_000m),
            ("Dang Van SS", "dangvanss@email.com", "+84-945-454-545", "001100323232", "3939 Long Bien, Hanoi", "7 years", 700_000_000m),
            ("Nguyen Thi TT", "nguyenthitt@email.com", "+84-946-464-646", "001100333333", "4040 Gia Lam, Hanoi", "5 years", 525_000_000m),
            ("Tran Van UU", "tranvanuu@email.com", "+84-947-474-747", "001100343434", "4141 Soc Son, Hanoi", "1 year", 245_000_000m),
            ("Le Thi VV", "lethivv@email.com", "+84-948-484-848", "001100353535", "4242 Hoan Kiem, Hanoi", "6 years", 610_000_000m),
            ("Pham Van WW", "phamvanww@email.com", "+84-949-494-949", "001100363636", "4343 Bac Tu Liem, Hanoi", "3 years", 365_000_000m),
            ("Hoang Thi XX", "hoangthixx@email.com", "+84-950-505-050", "001100373737", "4444 Tay Ho, Hanoi", "4 years", 485_000_000m),
        };

        public DataSeeder(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await SeedFranchisePackagesAsync();
            await SeedApplicationsAsync();
            await SeedFranchiseesAsync();
            await SeedPackageSelectionsAsync();
            await SeedContractsAsync();
            await SeedConsultationLogsAsync();
            await SeedSiteInspectionsAsync();
            await SeedRoyaltyTransactionsAsync();
        }

        private async Task SeedFranchisePackagesAsync()
        {
            if (await _context.FranchisePackages.AnyAsync()) return;

            await _context.FranchisePackages.AddRangeAsync(new List<FranchisePackage>
            {
                new FranchisePackage
                {
                    Id = BasicPackageId, Name = "Nike Basic",
                    Description = "Gói cơ bản dành cho cửa hàng vừa, phù hợp thành phố nhỏ hoặc huyện",
                    MinArea = 50m, MinCapital = 300_000_000m, FranchiseFee = 50_000_000m,
                    RoyaltyRate = 8.0m, ContractDurationMonths = 24,
                    AllowedRegions = "[\"South\",\"Central\",\"North\"]", IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-90)
                },
                new FranchisePackage
                {
                    Id = StandardPackageId, Name = "Nike Standard",
                    Description = "Gói tiêu chuẩn dành cho cửa hàng tại thành phố lớn",
                    MinArea = 100m, MinCapital = 500_000_000m, FranchiseFee = 100_000_000m,
                    RoyaltyRate = 8.0m, ContractDurationMonths = 36,
                    AllowedRegions = "[\"South\",\"Central\",\"North\"]", IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-90)
                },
                new FranchisePackage
                {
                    Id = PremiumPackageId, Name = "Nike Premium",
                    Description = "Gói cao cấp dành cho cửa hàng flagship tại trung tâm thương mại",
                    MinArea = 200m, MinCapital = 1_000_000_000m, FranchiseFee = 200_000_000m,
                    RoyaltyRate = 6.0m, ContractDurationMonths = 48,
                    AllowedRegions = "[\"South\",\"North\"]", IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-90)
                }
            });
            await _context.SaveChangesAsync();
        }

        private async Task SeedApplicationsAsync()
        {
            if (await _context.FranchiseApplications.AnyAsync()) return;

            var statuses = new[]
            {
                ApplicationStatus.Contracted, ApplicationStatus.Contracted, ApplicationStatus.Contracted,
                ApplicationStatus.Contracted, ApplicationStatus.Contracted, ApplicationStatus.Contracted,
                ApplicationStatus.Contracted, ApplicationStatus.Contracted, ApplicationStatus.Contracted,
                ApplicationStatus.Contracted,
                ApplicationStatus.Assigned, ApplicationStatus.AppointmentScheduled,
                ApplicationStatus.SurveySubmitted, ApplicationStatus.SurveyApproved,
                ApplicationStatus.PackageSelected, ApplicationStatus.Assigned,
                ApplicationStatus.AppointmentScheduled, ApplicationStatus.SurveySubmitted,
                ApplicationStatus.SurveyApproved, ApplicationStatus.SurveyRejected,
            };

            var apps = new List<FranchiseApplication>();
            for (int i = 0; i < 50; i++)
            {
                var d = ApplicantData[i];
                var daysAgo = (50 - i) * 2;
                var status = i < statuses.Length ? statuses[i] : ApplicationStatus.Submitted;
                var isAssigned = status != ApplicationStatus.Submitted;

                apps.Add(new FranchiseApplication
                {
                    Id = ApplicationIds[i], Code = $"FA-2026-{(i + 1):D3}",
                    FullName = d.Name, Email = d.Email, PhoneNumber = d.Phone,
                    NationalId = d.NID, Address = d.Address, BusinessExperience = d.Experience,
                    ExpectedCapital = d.Capital, PreferredRegion = Regions[i % 3], Status = status,
                    AssignedConsultantId = isAssigned ? TestConsultantUserId : null,
                    AssignedAt = isAssigned ? DateTime.UtcNow.AddDays(-daysAgo + 1) : null,
                    CreatedAt = DateTime.UtcNow.AddDays(-daysAgo)
                });
            }
            await _context.FranchiseApplications.AddRangeAsync(apps);
            await _context.SaveChangesAsync();
        }

        private async Task SeedFranchiseesAsync()
        {
            if (await _context.Franchisees.AnyAsync()) return;

            var franchisees = new List<Franchisee>();
            for (int i = 0; i < 10; i++)
            {
                var d = ApplicantData[i];
                franchisees.Add(new Franchisee
                {
                    Id = FranchiseeIds[i], ApplicationId = ApplicationIds[i],
                    UserId = FranchiseeUserIds[i], FullName = d.Name, Email = d.Email,
                    PhoneNumber = d.Phone, NationalId = d.NID, Status = FranchiseeStatus.Active,
                    CreatedAt = DateTime.UtcNow.AddDays(-(40 - i * 2))
                });
            }
            await _context.Franchisees.AddRangeAsync(franchisees);
            await _context.SaveChangesAsync();
        }

        private async Task SeedPackageSelectionsAsync()
        {
            if (await _context.PackageSelections.AnyAsync()) return;

            var packageRotation = new[] { StandardPackageId, BasicPackageId, PremiumPackageId, StandardPackageId,
                BasicPackageId, StandardPackageId, PremiumPackageId, BasicPackageId, StandardPackageId, BasicPackageId };
            var royaltyRates = new[] { 8.0m, 8.0m, 6.0m, 8.0m, 8.0m, 8.0m, 6.0m, 8.0m, 8.0m, 8.0m };
            var durations = new[] { 36, 24, 48, 36, 24, 36, 48, 24, 36, 24 };
            var notes = new[]
            {
                "Vị trí đắc địa tại Quận 1, diện tích phù hợp gói Standard",
                "Khu vực Đà Nẵng, gói Basic phù hợp với quy mô",
                "Địa điểm flagship tại Hà Nội, gói Premium",
                "Mặt tiền đường lớn tại HCM, gói Standard",
                "Khu vực Can Tho, gói Basic phù hợp",
                "Trung tâm thương mại HCM, gói Standard",
                "Vị trí premium Hà Nội, gói Premium",
                "Khu dân cư Đà Nẵng, gói Basic",
                "Khu vực văn phòng HCM, gói Standard",
                "Thành phố Hue, gói Basic phù hợp",
            };

            var selections = new List<PackageSelection>();
            for (int i = 0; i < 10; i++)
            {
                selections.Add(new PackageSelection
                {
                    Id = PackageSelectionIds[i], ApplicationId = ApplicationIds[i],
                    PackageId = packageRotation[i], ProposedRoyaltyRate = royaltyRates[i],
                    ProposedDurationMonths = durations[i], Notes = notes[i],
                    SelectedBy = TestConsultantUserId,
                    SelectedAt = DateTime.UtcNow.AddDays(-(35 - i * 2)),
                    CreatedAt = DateTime.UtcNow.AddDays(-(35 - i * 2))
                });
            }
            await _context.PackageSelections.AddRangeAsync(selections);
            await _context.SaveChangesAsync();
        }

        private async Task SeedContractsAsync()
        {
            if (await _context.FranchiseContracts.AnyAsync()) return;

            var regions = new[] { "South", "Central", "North", "South", "South", "North", "South", "Central", "South", "North" };
            var durations = new[] { 36, 24, 48, 36, 24, 36, 48, 24, 36, 24 };
            var rates = new[] { 8.0m, 8.0m, 6.0m, 8.0m, 8.0m, 8.0m, 6.0m, 8.0m, 8.0m, 8.0m };

            var contracts = new List<FranchiseContract>();
            for (int i = 0; i < 10; i++)
            {
                var startOffset = -(30 - i * 2);
                contracts.Add(new FranchiseContract
                {
                    Id = ContractIds[i], Code = $"FC-2026-{(i + 1):D3}",
                    FranchiseeId = FranchiseeIds[i], PackageSelectionId = PackageSelectionIds[i],
                    RoyaltyRate = rates[i], DurationMonths = durations[i],
                    StartDate = DateTime.UtcNow.AddDays(startOffset),
                    EndDate = DateTime.UtcNow.AddDays(startOffset).AddMonths(durations[i]),
                    Region = regions[i],
                    ContractFileUrl = $"https://storage.example.com/contracts/FC-2026-{(i + 1):D3}.pdf",
                    Status = ContractStatus.FullySigned,
                    FranchiseeSignedAt = DateTime.UtcNow.AddDays(startOffset + 1),
                    FranchiseeSignatureData = $"FRANCHISEE_SIG_DATA_{(i + 1):D3}",
                    AdminSignedAt = DateTime.UtcNow.AddDays(startOffset + 2),
                    AdminSignatureData = $"ADMIN_SIG_DATA_{(i + 1):D3}",
                    CreatedBy = TestAdminUserId, SignedBy = TestAdminUserId,
                    CreatedAt = DateTime.UtcNow.AddDays(startOffset - 2)
                });
            }
            await _context.FranchiseContracts.AddRangeAsync(contracts);
            await _context.SaveChangesAsync();
        }

        private async Task SeedConsultationLogsAsync()
        {
            if (await _context.ConsultationLogs.AnyAsync()) return;

            var contactMethods = new[] { "Email", "Phone", "OnSite", "Video", "Email" };
            var summaries = new[]
            {
                "Trao đổi ban đầu về yêu cầu vốn và địa điểm mong muốn.",
                "Thảo luận chi tiết điều kiện nhượng quyền và gói sản phẩm.",
                "Tư vấn lần 2, giải đáp thắc mắc về phí royalty.",
                "Hẹn lịch khảo sát địa điểm tại khu vực được chọn.",
                "Tổng kết quá trình tư vấn và chuẩn bị bước tiếp theo.",
            };

            var logs = new List<ConsultationLog>();
            // 5 logs per first 10 applications = 50 total
            for (int appIdx = 0; appIdx < 10; appIdx++)
            {
                for (int logIdx = 0; logIdx < 5; logIdx++)
                {
                    var daysAgo = 40 - appIdx * 3 - logIdx;
                    logs.Add(new ConsultationLog
                    {
                        Id = Guid.NewGuid(),
                        ApplicationId = ApplicationIds[appIdx],
                        ConsultantId = TestConsultantUserId,
                        ContactMethod = contactMethods[(appIdx + logIdx) % contactMethods.Length],
                        Summary = summaries[(appIdx + logIdx) % summaries.Length],
                        AppointmentDate = logIdx == 2 ? DateTime.UtcNow.AddDays(-daysAgo + 1) : null,
                        AppointmentLocation = logIdx == 2 ? ApplicantData[appIdx].Address : null,
                        NextAction = logIdx < 4 ? "Tiếp tục tư vấn bước tiếp theo" : "Hoàn tất hồ sơ",
                        CreatedAt = DateTime.UtcNow.AddDays(-daysAgo)
                    });
                }
            }
            await _context.ConsultationLogs.AddRangeAsync(logs);
            await _context.SaveChangesAsync();
        }

        private async Task SeedSiteInspectionsAsync()
        {
            if (await _context.SiteInspections.AnyAsync()) return;

            var statuses = new[]
            {
                InspectionStatus.ApprovedByAdmin, InspectionStatus.ApprovedByAdmin,
                InspectionStatus.ApprovedByAdmin, InspectionStatus.ApprovedByAdmin,
                InspectionStatus.ApprovedByAdmin, InspectionStatus.Pending,
                InspectionStatus.Pending, InspectionStatus.RejectedByAdmin,
                InspectionStatus.ApprovedByAdmin, InspectionStatus.ApprovedByAdmin,
            };

            var inspections = new List<SiteInspection>();
            for (int i = 0; i < 10; i++)
            {
                var d = ApplicantData[i];
                var status = statuses[i];
                inspections.Add(new SiteInspection
                {
                    Id = Guid.NewGuid(),
                    ApplicationId = ApplicationIds[i],
                    InspectedBy = TestConsultantUserId, // Guid, not string
                    AddressLine = d.Address,
                    City = Regions[i % 3] == "South" ? "Ho Chi Minh City"
                           : Regions[i % 3] == "Central" ? "Da Nang" : "Hanoi",
                    Region = Regions[i % 3],
                    Area = 80m + (i * 20m),
                    FrontWidth = 8m + i,
                    IsOwnedByApplicant = i % 3 == 0,
                    MonthlyRent = i % 3 != 0 ? 20_000_000m + (i * 1_000_000m) : null,
                    InspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-(38 - i * 3))),
                    Images = $"[\"https://storage.example.com/inspection/app{i + 1}_1.jpg\",\"https://storage.example.com/inspection/app{i + 1}_2.jpg\"]",
                    Notes = $"Địa điểm {(status == InspectionStatus.ApprovedByAdmin ? "đạt yêu cầu" : status == InspectionStatus.RejectedByAdmin ? "không đạt" : "đang chờ duyệt")}, diện tích {80 + i * 20}m2.",
                    Status = status,
                    AdminReviewNote = status == InspectionStatus.ApprovedByAdmin ? "Đồng ý. Địa điểm đạt yêu cầu." :
                                     status == InspectionStatus.RejectedByAdmin ? "Diện tích không đủ theo quy định gói." : null,
                    ReviewedBy = status != InspectionStatus.Pending ? TestAdminUserId : null,
                    ReviewedAt = status != InspectionStatus.Pending ? DateTime.UtcNow.AddDays(-(35 - i * 3)) : null,
                    CreatedAt = DateTime.UtcNow.AddDays(-(38 - i * 3))
                });
            }
            await _context.SiteInspections.AddRangeAsync(inspections);
            await _context.SaveChangesAsync();
        }

        private async Task SeedRoyaltyTransactionsAsync()
        {
            if (await _context.RoyaltyTransactions.AnyAsync()) return;

            // RoyaltyTransaction has: Id, FranchiseeId, ContractId, OrderId, OrderAmount, RoyaltyRate, RoyaltyAmount, Period
            // Seed 6 transactions per franchisee = 60 total (simulate 1 per month × 10 franchisees × 6 months)
            var transactions = new List<RoyaltyTransaction>();
            for (int monthOffset = 5; monthOffset >= 0; monthOffset--)
            {
                var period = DateTime.UtcNow.AddMonths(-monthOffset).ToString("yyyy-MM");
                for (int i = 0; i < 10; i++)
                {
                    var orderAmount = 50_000_000m + (i * 5_000_000m) + (monthOffset * 2_000_000m);
                    var royaltyRate = 8.0m;
                    var royaltyAmount = Math.Round(orderAmount * (royaltyRate / 100m), 0);

                    transactions.Add(new RoyaltyTransaction
                    {
                        Id = Guid.NewGuid(),
                        FranchiseeId = FranchiseeIds[i],
                        ContractId = ContractIds[i],
                        OrderId = Guid.NewGuid(), // Cross-service ref
                        OrderAmount = orderAmount,
                        RoyaltyRate = royaltyRate,
                        RoyaltyAmount = royaltyAmount,
                        Period = period,
                        CreatedAt = DateTime.UtcNow.AddMonths(-monthOffset).AddDays(-5)
                    });
                }
            }
            await _context.RoyaltyTransactions.AddRangeAsync(transactions);
            await _context.SaveChangesAsync();
        }
    }
}
