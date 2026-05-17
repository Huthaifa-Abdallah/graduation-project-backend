using Domain.Entities.BookComment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class BookCommentConfiguration : IEntityTypeConfiguration<BookComment>
    {
        public void Configure(EntityTypeBuilder<BookComment> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Body)
                .IsRequired()
                .HasMaxLength(2000);

            builder.HasOne(c => c.Book)
                .WithMany()
                .HasForeignKey(c => c.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.ReaderProfile)
                .WithMany()
                .HasForeignKey(c => c.ReaderProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(c => c.BookId);
        }
    }
}
