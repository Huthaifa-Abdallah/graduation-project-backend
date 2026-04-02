using Domain.Entities.Report;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class ReportConfiguration : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
            // Primary Key
            builder.HasKey(r => r.Id);

            // Foreign Key to User (Reporter)
            builder.HasOne(r => r.Reporter)
                .WithMany()
                .HasForeignKey(r => r.ReporterUserId)
                .OnDelete(DeleteBehavior.Restrict); // Keep reports even if user is soft-deleted

            // Properties
            builder.Property(r => r.Reason)
                .HasMaxLength(1000)
                .IsRequired();

            builder.Property(r => r.TargetType)
                .IsRequired();

            builder.Property(r => r.TargetId)
                .IsRequired();

            builder.Property(r => r.Status)
                .HasDefaultValue(ReportStatus.Pending)
                .IsRequired();

            builder.Property(r => r.CreatedAt)
                .IsRequired();

            builder.Property(r => r.ResolvedAt)
                .IsRequired(false);

            builder.Property(r => r.AdminNote)
                .HasMaxLength(500)
                .IsRequired(false);

            // Indexes — admin dashboards query by status and type constantly
            builder.HasIndex(r => r.Status);
            builder.HasIndex(r => r.TargetType);
            builder.HasIndex(r => r.ReporterUserId);
            builder.HasIndex(r => r.CreatedAt);

            // Composite: find all reports for a specific target fast
            builder.HasIndex(r => new { r.TargetType, r.TargetId });
        }
    }
}
