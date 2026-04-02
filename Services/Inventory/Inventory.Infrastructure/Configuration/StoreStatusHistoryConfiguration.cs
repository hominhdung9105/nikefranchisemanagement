using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;

namespace Inventory.Infrastructure.Configuration
{
    public class StoreStatusHistoryConfiguration : IEntityTypeConfiguration<StoreStatusHistory>
    {
        public void Configure(EntityTypeBuilder<StoreStatusHistory> builder)
        {
            builder.ToTable("StoreStatusHistories");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.FromStatus)
                .HasConversion<byte?>()
                .IsRequired(false);

            builder.Property(x => x.ToStatus)
                .IsRequired()
                .HasConversion<byte>();

            builder.Property(x => x.Note)
                .HasMaxLength(1000);

            // Cross-service reference to IAM.Users - no physical FK
            builder.Property(x => x.ChangedBy).IsRequired();
            builder.Property(x => x.ChangedAt).IsRequired();

            builder.HasIndex(x => x.StoreId);
            builder.HasIndex(x => x.ChangedAt);

            builder.HasOne(x => x.Store)
                .WithMany(x => x.StatusHistories)
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
