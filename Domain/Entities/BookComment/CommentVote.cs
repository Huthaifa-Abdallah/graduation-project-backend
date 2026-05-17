using System;

namespace Domain.Entities.BookComment
{
    public enum VoteType : byte
    {
        Upvote = 0,
        Downvote = 1
    }

    public class CommentVote
    {
        public int Id { get; private set; }
        public int CommentId { get; private set; }
        public int ReaderProfileId { get; private set; }
        public VoteType VoteType { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Navigation properties
        public BookComment Comment { get; private set; } = default!;
        public ReaderProfile.ReaderProfile ReaderProfile { get; private set; } = default!;

        private CommentVote() { } // EF Core

        public CommentVote(int commentId, int readerProfileId, VoteType voteType)
        {
            CommentId = commentId;
            ReaderProfileId = readerProfileId;
            VoteType = voteType;
            CreatedAt = DateTime.UtcNow;
        }

        public void SwitchVote(VoteType newVoteType)
        {
            if (VoteType == newVoteType) return;
            VoteType = newVoteType;
            CreatedAt = DateTime.UtcNow; // update timestamp on change
        }
    }
}
