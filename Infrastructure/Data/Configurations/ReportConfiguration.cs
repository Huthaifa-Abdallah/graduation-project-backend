using Domain.Entities.Report;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class ReportConfiguration : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
            builder.HasKey(r => r.Id);

            // Reporter FK
            builder.HasOne(r => r.Reporter)
                .WithMany()
                .HasForeignKey(r => r.ReporterUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Reason FK — optional (null when "Other" selected)
            builder.HasOne(r => r.Reason)
                .WithMany()
                .HasForeignKey(r => r.ReasonId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            // Properties
            builder.Property(r => r.ReporterRole).IsRequired();

            builder.Property(r => r.CustomReason)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(r => r.Description)
                .HasMaxLength(2000)
                .IsRequired(false);

            builder.Property(r => r.Status)
                .HasDefaultValue(ReportStatus.Waiting)
                .IsRequired();

            builder.Property(r => r.AdminFeedback)
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(r => r.CreatedAt).IsRequired();
            builder.Property(r => r.UpdatedAt).IsRequired(false);

            // Indexes
            builder.HasIndex(r => r.Status);
            builder.HasIndex(r => r.ReporterRole);
            builder.HasIndex(r => r.ReporterUserId);
            builder.HasIndex(r => r.CreatedAt);
        }
    }
}
