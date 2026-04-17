using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.ReadingSession;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Infrastructure.Data.Configurations
{
    public class ReadingSessionConfiguration : IEntityTypeConfiguration<ReadingSession>
    {
        public void Configure(EntityTypeBuilder<ReadingSession> builder)
        {
            // Primary Key
            builder.HasKey(rs => rs.Id);

            // Foreign Key to ReaderProfile
            builder.HasOne(rs => rs.ReaderProfile)
                .WithMany(r => r.ReadingSessions)
                .HasForeignKey(rs => rs.ReaderProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            // Foreign Key to Book
            builder.HasOne(rs => rs.Book)
                .WithMany(b => b.ReadingSessions)
                .HasForeignKey(rs => rs.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            // Properties
            builder.Property(rs => rs.CurrentPage)
                .IsRequired();

            builder.Property(rs => rs.TotalPages)
                .IsRequired();

            builder.Property(rs => rs.StartedAt)
                .IsRequired();

            builder.Property(rs => rs.LastReadAt)
                .IsRequired(false);

            builder.Property(rs => rs.TotalReadingTimeMinutes)
                .IsRequired();

            builder.Property(rs => rs.IsCompleted)
                .IsRequired();

            // Indexes
            builder.HasIndex(rs => rs.ReaderProfileId);
            builder.HasIndex(rs => rs.BookId);
            builder.HasIndex(rs => new { rs.ReaderProfileId, rs.BookId });
            builder.HasIndex(rs => rs.IsCompleted);
        }
    }
}