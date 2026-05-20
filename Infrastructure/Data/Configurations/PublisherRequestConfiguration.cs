using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.PublisherRequest;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Infrastructure.Data.Configurations
{
    public class PublisherRequestConfiguration : IEntityTypeConfiguration<PublisherRequest>
    {
        public void Configure(EntityTypeBuilder<PublisherRequest> builder)
        {
            // Primary Key
            builder.HasKey(pr => pr.Id);

            // Foreign Key to AuthorProfile
            builder.HasOne(pr => pr.AuthorProfile)
                .WithMany(a => a.PublisherRequests)
                .HasForeignKey(pr => pr.AuthorProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            // Foreign Key to Admin (who reviewed)
            builder.HasOne(pr => pr.ReviewedByAdmin)
                .WithMany()
                .HasForeignKey(pr => pr.ReviewedByAdminId)
                .OnDelete(DeleteBehavior.NoAction);

            // Properties
            builder.Property(pr => pr.RequestMessage)
                .HasMaxLength(1000)
                .IsRequired();

            builder.Property(pr => pr.Status)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(pr => pr.AdminNotes)
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(pr => pr.BookTitle)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(pr => pr.BookEpubFileUrl)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(pr => pr.BookCoverImageUrl)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(pr => pr.BookIsbn)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(pr => pr.BookSummary)
                .HasMaxLength(3000)
                .IsRequired(false);

            builder.Property(pr => pr.BookPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired(false);

            builder.Property(pr => pr.BookTotalPages)
                .IsRequired(false);

            builder.Property(pr => pr.BookCategoryId)
                .IsRequired(false);

            builder.Property(pr => pr.BookLanguageId)
                .IsRequired(false);

            builder.Property(pr => pr.CreatedAt)
                .IsRequired();

            builder.Property(pr => pr.ReviewedAt)
                .IsRequired(false);

            // Indexes
            builder.HasIndex(pr => pr.AuthorProfileId);
            builder.HasIndex(pr => pr.Status);
            builder.HasIndex(pr => pr.CreatedAt);
        }
    }
}