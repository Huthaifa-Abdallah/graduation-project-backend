using Domain.Entities.AppSetting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class AppSettingConfiguration : IEntityTypeConfiguration<AppSetting>
    {
        public void Configure(EntityTypeBuilder<AppSetting> builder)
        {
            // Primary Key is the Key string itself
            builder.HasKey(s => s.Key);

            builder.Property(s => s.Key)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.Value)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(s => s.UpdatedAt)
                .IsRequired();

            // Seed default settings
            builder.HasData(new[]
            {
                new { Key = "TokensPerHour", Value = "10", UpdatedAt = new System.DateTime(2025, 1, 1, 0, 0, 0, System.DateTimeKind.Utc) },
                new { Key = "TokensPerUSD", Value = "10", UpdatedAt = new System.DateTime(2025, 1, 1, 0, 0, 0, System.DateTimeKind.Utc) }
            });
        }
    }
}
