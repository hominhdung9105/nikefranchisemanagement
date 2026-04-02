using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reporting.Domain.Entities;

namespace Reporting.Infrastructure.Configuration
{
    public class MonthlyRoyaltyReportConfiguration : IEntityTypeConfiguration<MonthlyRoyaltyReport>
    {
        public void Configure(EntityTypeBuilder<MonthlyRoyaltyReport> builder)
        {
            builder.ToTable("MonthlyRoyaltyReports");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.FranchiseeId).IsRequired();
            builder.Property(x => x.Period).IsRequired().HasMaxLength(10);
            builder.Property(x => x.TotalOrders).IsRequired();
            builder.Property(x => x.GrossRevenue).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.TotalRoyaltyFee).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.NetRevenue).IsRequired().HasColumnType("decimal(18,2)");

            builder.HasIndex(x => new { x.FranchiseeId, x.Period }).IsUnique();
        }
    }
}
