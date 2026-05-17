using Domain.Entities.Report;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class ReportReasonConfiguration : IEntityTypeConfiguration<ReportReason>
    {
        public void Configure(EntityTypeBuilder<ReportReason> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Label)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(r => r.AppliesTo)
                .IsRequired();

            builder.Property(r => r.IsActive)
                .HasDefaultValue(true)
                .IsRequired();

            builder.Property(r => r.IsSystemDefault)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(r => r.CreatedAt)
                .IsRequired();

            builder.HasIndex(r => r.AppliesTo);
            builder.HasIndex(r => r.IsActive);

            // ──────────────────────────────────────────────────────────────
            // Seed Data — default reasons seeded via HasData (fixed IDs)
            // Reader  = 0, Author = 1, Both = 2
            // ──────────────────────────────────────────────────────────────
            var now = new System.DateTime(2026, 1, 1, 0, 0, 0, System.DateTimeKind.Utc);
            
            builder.HasData(
                // ── Reader Reasons ──
                new { Id = 1,  Label = "Inappropriate / Offensive Content", AppliesTo = ReasonAppliesTo.Reader, IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(1) },
                new { Id = 2,  Label = "Spam or Fake Information",           AppliesTo = ReasonAppliesTo.Reader, IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(2) },
                new { Id = 3,  Label = "Copyright Violation",                AppliesTo = ReasonAppliesTo.Reader, IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(3) },
                new { Id = 4,  Label = "Misleading Description",             AppliesTo = ReasonAppliesTo.Reader, IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(4) },
                new { Id = 5,  Label = "Incorrect Category or Language",     AppliesTo = ReasonAppliesTo.Reader, IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(5) },
                new { Id = 6,  Label = "AI Response Was Harmful or Wrong",   AppliesTo = ReasonAppliesTo.Reader, IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(6) },

                // ── Author Reasons ──
                new { Id = 7,  Label = "Plagiarism",                         AppliesTo = ReasonAppliesTo.Author, IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(7) },
                new { Id = 8,  Label = "Fake Reviews or Manipulation",       AppliesTo = ReasonAppliesTo.Author, IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(8) },
                new { Id = 9,  Label = "Abusive Reader Behavior",            AppliesTo = ReasonAppliesTo.Author, IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(9) },
                new { Id = 10, Label = "Incorrect Book Information",         AppliesTo = ReasonAppliesTo.Author, IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(10) },
                new { Id = 11, Label = "Platform Policy Violation",          AppliesTo = ReasonAppliesTo.Author, IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(11) },

                // ── Shared (Both) ──
                new { Id = 12, Label = "Other",                              AppliesTo = ReasonAppliesTo.Both,   IsActive = true, IsSystemDefault = true, CreatedAt = now.AddMinutes(12) }
            );
        }
    }
}
