using Franchise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Franchise.Infrastructure.Configuration
{
    public class ConsultationLogConfiguration : IEntityTypeConfiguration<ConsultationLog>
    {
        public void Configure(EntityTypeBuilder<ConsultationLog> builder)
        {
            builder.ToTable("ConsultationLogs");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ConsultantId).IsRequired();
            builder.Property(x => x.ContactMethod).IsRequired().HasMaxLength(20);
            builder.Property(x => x.Summary).IsRequired().HasMaxLength(4000);
            builder.Property(x => x.AppointmentLocation).HasMaxLength(500);
            builder.Property(x => x.NextAction).HasMaxLength(1000);

            builder.HasIndex(x => x.ApplicationId);
            builder.HasIndex(x => x.ConsultantId);

            builder.HasOne(x => x.Application)
                .WithMany(x => x.ConsultationLogs)
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
