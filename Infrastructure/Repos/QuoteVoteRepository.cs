using Application.Abstractions;
using Domain.Entities.BookComment;
using Domain.Entities.Quote;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class QuoteVoteRepository : IQuoteVoteRepository
    {
        private readonly ApplicationDbContext _db;

        public QuoteVoteRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<QuoteVote?> GetVoteAsync(int quoteId, int readerProfileId, CancellationToken ct = default)
        {
            return await _db.QuoteVotes
                .FirstOrDefaultAsync(v => v.QuoteId == quoteId && v.ReaderProfileId == readerProfileId, ct);
        }

        public async Task<int> GetUpvoteCountAsync(int quoteId, CancellationToken ct = default)
        {
            return await _db.QuoteVotes
                .Where(v => v.QuoteId == quoteId && v.VoteType == VoteType.Upvote)
                .CountAsync(ct);
        }

        public async Task<int> GetDownvoteCountAsync(int quoteId, CancellationToken ct = default)
        {
            return await _db.QuoteVotes
                .Where(v => v.QuoteId == quoteId && v.VoteType == VoteType.Downvote)
                .CountAsync(ct);
        }

        public async Task AddAsync(QuoteVote vote, CancellationToken ct = default)
        {
            await _db.QuoteVotes.AddAsync(vote, ct);
        }

        public Task UpdateAsync(QuoteVote vote, CancellationToken ct = default)
        {
            _db.QuoteVotes.Update(vote);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(QuoteVote vote, CancellationToken ct = default)
        {
            _db.QuoteVotes.Remove(vote);
            return Task.CompletedTask;
        }
    }
}
