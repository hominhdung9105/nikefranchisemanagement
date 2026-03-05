using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PurchaseOrder.Domain.Entities;

namespace PurchaseOrder.Infrastructure.Configuration
{
    public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder.Domain.Entities.PurchaseOrder>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrder.Domain.Entities.PurchaseOrder> builder)
        {
            builder.ToTable("PurchaseOrders");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
            builder.Property(x => x.FranchiseeId).IsRequired();
            builder.Property(x => x.StoreId).IsRequired();
            builder.Property(x => x.Status).IsRequired().HasConversion<int>();
            builder.Property(x => x.TotalAmount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.Note).HasMaxLength(1000);
            builder.Property(x => x.RejectReason).HasMaxLength(1000);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.FranchiseeId);
            builder.HasIndex(x => x.StoreId);

            builder.HasMany(x => x.Items)
                .WithOne(x => x.PurchaseOrder)
                .HasForeignKey(x => x.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
