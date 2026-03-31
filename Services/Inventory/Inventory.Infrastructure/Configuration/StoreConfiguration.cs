using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;

namespace Inventory.Infrastructure.Configuration
{
    public class StoreConfiguration : IEntityTypeConfiguration<Store>
    {
        public void Configure(EntityTypeBuilder<Store> builder)
        {
            builder.ToTable("Stores");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(s => s.AddressLine)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(s => s.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.Region)
                .HasMaxLength(200);

            builder.Property(s => s.Area)
                .IsRequired()
                .HasColumnType("decimal(10,2)");

            builder.Property(s => s.Phone)
                .HasMaxLength(20);

            builder.Property(s => s.Email)
                .HasMaxLength(255);

            // Cross-service references - no physical FK
            builder.Property(s => s.FranchiseeId).IsRequired();
            builder.Property(s => s.ContractId).IsRequired();
            builder.Property(s => s.ManagerUserId);
            builder.Property(s => s.AssignedInspectorId);
            builder.Property(s => s.AssignedInspectorAt);

            builder.Property(s => s.Status)
                .IsRequired()
                .HasDefaultValue(StoreStatus.Construction)
                .HasConversion<byte>();

            builder.Property(s => s.CreatedAt).IsRequired();
            builder.Property(s => s.UpdatedAt);

            // Relationships
            builder.HasMany(s => s.Inventories)
                .WithOne(i => i.Store)
                .HasForeignKey(i => i.StoreId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.Transactions)
                .WithOne(t => t.Store)
                .HasForeignKey(t => t.StoreId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.StatusHistories)
                .WithOne(h => h.Store)
                .HasForeignKey(h => h.StoreId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(s => s.Name);
            builder.HasIndex(s => s.Status);
            builder.HasIndex(s => s.City);
            builder.HasIndex(s => s.FranchiseeId);
            builder.HasIndex(s => s.ContractId).IsUnique(); // one store per contract
            builder.HasIndex(s => s.AssignedInspectorId);
        }
    }
}
