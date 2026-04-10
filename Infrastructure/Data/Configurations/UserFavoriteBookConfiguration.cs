using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.UserFavoriteBook;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class UserFavoriteBookConfiguration : IEntityTypeConfiguration<UserFavoriteBook>
    {
        public void Configure(EntityTypeBuilder<UserFavoriteBook> builder)
        {
            // Composite Primary Key
            builder.HasKey(ufb => new { ufb.ReaderProfileId, ufb.BookId });

            // Foreign Key to ReaderProfile
            builder.HasOne(ufb => ufb.ReaderProfile)
                .WithMany(r => r.FavoriteBooks)
                .HasForeignKey(ufb => ufb.ReaderProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            // Foreign Key to Book
            builder.HasOne(ufb => ufb.Book)
                .WithMany(b => b.FavoritedBy)
                .HasForeignKey(ufb => ufb.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            // Properties
            builder.Property(ufb => ufb.AddedAt)
                .IsRequired();
                
            builder.Property(ufb => ufb.Status)
                .IsRequired();

            // Indexes
            builder.HasIndex(ufb => ufb.ReaderProfileId);
            builder.HasIndex(ufb => ufb.BookId);
            builder.HasIndex(ufb => ufb.AddedAt);
            builder.HasIndex(ufb => ufb.Status);
        }
    }
}