using Domain.Entities.Otp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class OtpCodeConfiguration : IEntityTypeConfiguration<OtpCode>
    {
        public void Configure(EntityTypeBuilder<OtpCode> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Email)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(o => o.Code)
                .IsUnicode(false)
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(o => o.Purpose)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(o => o.NewEmail)
                .HasMaxLength(150);

            builder.Property(o => o.CreatedAt)
                .IsRequired();

            builder.Property(o => o.ExpiresAt)
                .IsRequired();

            builder.Property(o => o.IsUsed)
                .HasDefaultValue(false);

            // Indexes for faster lookups
            builder.HasIndex(o => new { o.Email, o.Purpose, o.IsUsed });
        }
    }
}
