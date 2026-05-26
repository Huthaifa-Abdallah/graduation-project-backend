using Domain.Entities.Quote;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class QuoteVoteConfiguration : IEntityTypeConfiguration<QuoteVote>
    {
        public void Configure(EntityTypeBuilder<QuoteVote> builder)
        {
            builder.HasKey(v => v.Id);

            builder.Property(v => v.VoteType)
                .HasConversion<byte>();

            builder.HasOne(v => v.Quote)
                .WithMany(q => q.Votes)
                .HasForeignKey(v => v.QuoteId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(v => v.ReaderProfile)
                .WithMany()
                .HasForeignKey(v => v.ReaderProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            // UNIQUE constraint: One vote per user per quote
            builder.HasIndex(v => new { v.QuoteId, v.ReaderProfileId }).IsUnique();
        }
    }
}
