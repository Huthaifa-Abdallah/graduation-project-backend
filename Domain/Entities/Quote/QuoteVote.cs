using Domain.Entities.BookComment;
using System;

namespace Domain.Entities.Quote
{
    public class QuoteVote
    {
        public int Id { get; private set; }
        public int QuoteId { get; private set; }
        public int ReaderProfileId { get; private set; }
        public VoteType VoteType { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Navigation properties
        public Quote Quote { get; private set; } = default!;
        public ReaderProfile.ReaderProfile ReaderProfile { get; private set; } = default!;

        private QuoteVote() { } // EF Core

        public QuoteVote(int quoteId, int readerProfileId, VoteType voteType)
        {
            QuoteId = quoteId;
            ReaderProfileId = readerProfileId;
            VoteType = voteType;
            CreatedAt = DateTime.UtcNow;
        }

        public void SwitchVote(VoteType newVoteType)
        {
            if (VoteType == newVoteType) return;
            VoteType = newVoteType;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
