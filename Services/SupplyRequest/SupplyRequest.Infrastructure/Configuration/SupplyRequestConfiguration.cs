using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyRequest.Domain.Enums;

namespace SupplyRequest.Infrastructure.Configuration
{
    public class SupplyRequestConfiguration : IEntityTypeConfiguration<SupplyRequest.Domain.Entities.SupplyRequest>
    {
        public void Configure(EntityTypeBuilder<SupplyRequest.Domain.Entities.SupplyRequest> builder)
        {
            builder.ToTable("SupplyRequests");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(r => r.Code)
                .IsUnique();

            // Cross-service references - no physical FK
            builder.Property(r => r.StoreId)
                .IsRequired();

            builder.Property(r => r.RequesterId)
                .IsRequired();

            builder.Property(r => r.Status)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(r => r.ApprovedBy);
            builder.Property(r => r.RejectedBy);

            builder.Property(r => r.RejectReason)
                .HasMaxLength(500);

            builder.Property(r => r.RequestedAt)
                .IsRequired();

            builder.Property(r => r.ApprovedAt);
            builder.Property(r => r.UpdatedAt);

            // Relationships
            builder.HasMany(r => r.Items)
                .WithOne(i => i.Request)
                .HasForeignKey(i => i.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(r => r.StoreId);
            builder.HasIndex(r => r.RequesterId);
            builder.HasIndex(r => r.Status);
            builder.HasIndex(r => r.RequestedAt);
        }
    }
}
