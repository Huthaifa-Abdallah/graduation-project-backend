using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.Book;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Infrastructure.Data.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            // Primary Key
            builder.HasKey(b => b.Id);

            // Foreign Key to Author
            builder.HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(b => b.AuthorId)
                .IsRequired(false);

            builder.Property(b => b.ExternalAuthorName)
                .HasMaxLength(200)
                .IsRequired(false);

            // Foreign Key to Category
            builder.HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Properties
            builder.Property(b => b.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(b => b.Description)
                .HasMaxLength(2000)
                .IsRequired(false);

            builder.Property(b => b.Isbn)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(b => b.TotalPages)
                .IsRequired();

            builder.Property(b => b.CoverImageUrl)
                .HasMaxLength(500)
                .IsRequired(false);

            // Foreign Key to Language
            builder.HasOne(b => b.Language)
                .WithMany(l => l.Books)
                .HasForeignKey(b => b.LanguageId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Property(b => b.EpubFileUrl)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(b => b.PublishedAt)
                .IsRequired(false);

            builder.Property(b => b.PublishedYear)
                .IsRequired(false);

            builder.Property(b => b.IsPublished)
                .IsRequired();

            builder.Property(b => b.CreatedAt)
                .IsRequired();

            builder.Property(b => b.ViewCount)
                .IsRequired();

            builder.Property(b => b.ReadCount)
                .IsRequired();

            builder.Property(b => b.AverageRating)
                .HasColumnType("decimal(3,2)") // Supports up to 9.99 (max rating is 5.00)
                .IsRequired();

            builder.Property(b => b.RatingsCount)
                .IsRequired();
                
            builder.Property(b => b.TotalRatingScore)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            // Indexes
            builder.HasIndex(b => b.Title);
            builder.HasIndex(b => b.AuthorId);
            builder.HasIndex(b => b.CategoryId);
            builder.HasIndex(b => b.IsPublished);
            builder.HasIndex(b => b.ViewCount);
            builder.HasIndex(b => b.ReadCount);
            builder.HasIndex(b => b.LanguageId);
            builder.HasIndex(b => b.AverageRating); // Enable fast sorting by popular books
            builder.HasIndex(b => b.PublishedAt);   // Newly-added books filter & sort
            builder.HasIndex(b => b.CreatedAt);     // Paged books sort

            // Composite index: covers Trending & Recommended queries
            // (WHERE IsPublished = 1 ORDER BY ViewCount DESC)
            builder.HasIndex(b => new { b.IsPublished, b.ViewCount });
        }
    }
}