using Domain.Entities.ReaderLevel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class ReaderLevelConfiguration : IEntityTypeConfiguration<ReaderLevel>
    {
        public void Configure(EntityTypeBuilder<ReaderLevel> builder)
        {
            builder.HasKey(rl => rl.Id);

            builder.Property(rl => rl.LevelNumber)
                .IsRequired();

            builder.Property(rl => rl.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(rl => rl.Description)
                .HasMaxLength(500);

            builder.Property(rl => rl.IconUrl)
                .HasMaxLength(500);

            builder.Property(rl => rl.MinTokens)
                .IsRequired();

            builder.Property(rl => rl.MaxTokens)
                .IsRequired(false);

            builder.Property(rl => rl.IsDefault)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(rl => rl.CreatedAt)
                .IsRequired();

            // Indexes
            builder.HasIndex(rl => rl.LevelNumber)
                .IsUnique();

            builder.HasIndex(rl => rl.MinTokens);
        }
    }
}
