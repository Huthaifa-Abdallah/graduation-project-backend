using Domain.Entities.BookPurchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class BookPurchaseConfiguration : IEntityTypeConfiguration<BookPurchase>
    {
        public void Configure(EntityTypeBuilder<BookPurchase> builder)
        {
            builder.HasKey(bp => bp.Id);

            builder.Property(bp => bp.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(bp => bp.TokensSpent)
                .IsRequired();

            builder.Property(bp => bp.PurchaseType)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(bp => bp.PurchasedAt)
                .IsRequired();

            // Relationships
            builder.HasOne(bp => bp.ReaderProfile)
                .WithMany()
                .HasForeignKey(bp => bp.ReaderProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(bp => bp.Book)
                .WithMany()
                .HasForeignKey(bp => bp.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
