using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.ReaderProfile;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.AuthorProfile;

namespace Infrastructure.Data.Configurations
{
    public class ReaderProfileConfiguration : IEntityTypeConfiguration<ReaderProfile>
    {
        public void Configure(EntityTypeBuilder<ReaderProfile> builder)
        {
            // Primary Key
            builder.HasKey(r => r.Id);

            // Foreign Key to User
            builder.HasOne(r => r.User)
                .WithOne(u => u.ReaderProfile)
                .HasForeignKey<ReaderProfile>(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Properties
            builder.Property(r => r.TotalReadingTimeMinutes)
                .IsRequired();

            builder.Property(r => r.BooksReadCount)
                .IsRequired();

            builder.Property(r => r.CurrentStreak)
                .IsRequired();

            builder.Property(r => r.LongestStreak)
                .IsRequired();

            builder.Property(r => r.LastReadDate)
                .IsRequired(false);

            builder.Property(r => r.TokenBalance)
                .IsRequired();

            builder.Property(r => r.TotalTokensEarned)
                .IsRequired();

            builder.Property(r => r.CreatedAt)
                .IsRequired();

            // Indexes
            builder.HasIndex(r => r.UserId)
                .IsUnique();

            builder.HasIndex(r => r.CurrentStreak);
            builder.HasIndex(r => r.TokenBalance);
        }
    }
}