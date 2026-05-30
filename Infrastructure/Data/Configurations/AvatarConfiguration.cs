using Domain.Entities.Avatar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class AvatarConfiguration : IEntityTypeConfiguration<Avatar>
    {
        public void Configure(EntityTypeBuilder<Avatar> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(a => a.ImageUrl)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(a => a.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(a => a.CreatedAt)
                .IsRequired();

            builder.HasIndex(a => a.IsActive);

            // Seed br3e avatar
            builder.HasData(new
            {
                Id = 36,
                Name = "Br3e Owl",
                ImageUrl = "https://graduation-project-backend-j3bw.onrender.com/avatars/br3e.jpeg",
                IsActive = true,
                CreatedAt = new DateTime(2026, 5, 30, 0, 0, 0, DateTimeKind.Utc)
            });
        }
    }
}
