using Domain.Entities.BookReview;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class BookReviewConfiguration : IEntityTypeConfiguration<BookReview>
    {
        public void Configure(EntityTypeBuilder<BookReview> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Rating)
                .IsRequired()
                .HasColumnType("decimal(2,1)"); // E.g. 4.5

            builder.Property(r => r.Text)
                .HasMaxLength(2000)
                .IsRequired(false);

            // One user can only have one review per book
            builder.HasIndex(r => new { r.ReaderProfileId, r.BookId })
                .IsUnique();

            // Foreign Keys
            builder.HasOne(r => r.ReaderProfile)
                .WithMany(rp => rp.Reviews)
                .HasForeignKey(r => r.ReaderProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.Book)
                .WithMany(b => b.Reviews) 
                .HasForeignKey(r => r.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
