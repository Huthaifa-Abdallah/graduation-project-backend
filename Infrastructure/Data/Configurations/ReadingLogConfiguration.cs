using Domain.Entities.ReaderProfile;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class ReadingLogConfiguration : IEntityTypeConfiguration<ReadingLog>
    {
        public void Configure(EntityTypeBuilder<ReadingLog> builder)
        {
            builder.HasKey(l => l.Id);

            builder.Property(l => l.Date)
                .IsRequired();

            builder.Property(l => l.MinutesRead)
                .IsRequired();

            builder.HasOne(l => l.ReaderProfile)
                .WithMany(r => r.ReadingLogs)
                .HasForeignKey(l => l.ReaderProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(l => new { l.ReaderProfileId, l.Date })
                .IsUnique();
        }
    }
}
