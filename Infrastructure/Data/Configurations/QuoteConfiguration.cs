using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.Quote;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Infrastructure.Data.Configurations
{
    public class QuoteConfiguration : IEntityTypeConfiguration<Quote>
    {
        public void Configure(EntityTypeBuilder<Quote> builder)
        {
            // Primary Key
            builder.HasKey(q => q.Id);

            // Foreign Key to ReaderProfile
            builder.HasOne(q => q.ReaderProfile)
                .WithMany(r => r.Quotes)
                .HasForeignKey(q => q.ReaderProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            // Foreign Key to Book
            builder.HasOne(q => q.Book)
                .WithMany(b => b.Quotes)
                .HasForeignKey(q => q.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            // Properties
            builder.Property(q => q.Content)
                .HasMaxLength(1000)
                .IsRequired();

            builder.Property(q => q.PageNumber)
                .IsRequired();

            builder.Property(q => q.IsPublic)
                .IsRequired();

            builder.Property(q => q.CreatedAt)
                .IsRequired();

            // Indexes
            builder.HasIndex(q => q.ReaderProfileId);
            builder.HasIndex(q => q.BookId);
            builder.HasIndex(q => q.IsPublic);
            builder.HasIndex(q => q.CreatedAt);
        }
    }
}