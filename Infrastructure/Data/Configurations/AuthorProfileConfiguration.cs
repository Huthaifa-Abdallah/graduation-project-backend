using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.AuthorProfile;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class AuthorProfileConfiguration : IEntityTypeConfiguration<AuthorProfile>
    {
        public void Configure(EntityTypeBuilder<AuthorProfile> builder)
        {
            // Primary Key
            builder.HasKey(a => a.Id);

            // Foreign Key to User
            builder.HasOne(a => a.User)
                .WithOne(u => u.AuthorProfile)
                .HasForeignKey<AuthorProfile>(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Foreign Key to Admin (who approved)
            builder.HasOne(a => a.ApprovedByAdmin)
                .WithMany()
                .HasForeignKey(a => a.ApprovedByAdminId)
                .OnDelete(DeleteBehavior.NoAction);

            // Properties
            builder.Property(a => a.Bio)
                .HasMaxLength(1000)
                .IsRequired();

            builder.Property(a => a.Website)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(a => a.IsApproved)
                .IsRequired();

            builder.Property(a => a.ApprovedAt)
                .IsRequired(false);

            builder.Property(a => a.TotalBooksPublished)
                .IsRequired();

            builder.Property(a => a.TotalBooksSubmitted)
                .IsRequired();

            builder.Property(a => a.CreatedAt)
                .IsRequired();

            // Indexes
            builder.HasIndex(a => a.UserId)
                .IsUnique();

            builder.HasIndex(a => a.IsApproved);
        }
    }
}