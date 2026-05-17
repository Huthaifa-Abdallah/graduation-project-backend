using Domain.Entities.BookComment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class CommentVoteConfiguration : IEntityTypeConfiguration<CommentVote>
    {
        public void Configure(EntityTypeBuilder<CommentVote> builder)
        {
            builder.HasKey(v => v.Id);

            builder.Property(v => v.VoteType)
                .HasConversion<byte>();

            builder.HasOne(v => v.Comment)
                .WithMany(c => c.Votes)
                .HasForeignKey(v => v.CommentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(v => v.ReaderProfile)
                .WithMany()
                .HasForeignKey(v => v.ReaderProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            // UNIQUE constraint: One vote per user per comment
            builder.HasIndex(v => new { v.CommentId, v.ReaderProfileId }).IsUnique();
        }
    }
}
