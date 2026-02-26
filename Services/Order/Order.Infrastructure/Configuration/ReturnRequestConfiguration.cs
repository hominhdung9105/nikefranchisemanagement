using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Configuration
{
    public class ReturnRequestConfiguration : IEntityTypeConfiguration<ReturnRequest>
    {
        public void Configure(EntityTypeBuilder<ReturnRequest> builder)
        {
            builder.ToTable("ReturnRequests");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.OrderId)
                .IsRequired();

            // Cross-service reference to UserProfile.CustomerProfiles - no physical FK
            builder.Property(r => r.CustomerId)
                .IsRequired();

            builder.Property(r => r.Status)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(r => r.Reason)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(r => r.RefundAmount)
                .HasPrecision(18, 2);

            builder.Property(r => r.ReturnMethod)
                .HasMaxLength(50);

            builder.Property(r => r.Images)
                .HasMaxLength(2000);

            // Cross-service reference to IAM.Users - no physical FK
            builder.Property(r => r.VerifiedBy);

            builder.Property(r => r.CreatedAt)
                .IsRequired();

            builder.Property(r => r.UpdatedAt);

            // Relationships
            builder.HasMany(r => r.ReturnRequestItems)
                .WithOne(i => i.ReturnRequest)
                .HasForeignKey(i => i.ReturnRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(r => r.OrderId);
            builder.HasIndex(r => r.CustomerId);
            builder.HasIndex(r => r.Status);
            builder.HasIndex(r => r.CreatedAt);
        }
    }
}
