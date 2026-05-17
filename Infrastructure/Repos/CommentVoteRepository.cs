using Application.Abstractions;
using Domain.Entities.BookComment;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class CommentVoteRepository : ICommentVoteRepository
    {
        private readonly ApplicationDbContext _db;

        public CommentVoteRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<CommentVote?> GetVoteAsync(int commentId, int readerProfileId, CancellationToken ct = default)
        {
            return await _db.CommentVotes
                .FirstOrDefaultAsync(v => v.CommentId == commentId && v.ReaderProfileId == readerProfileId, ct);
        }

        public async Task<int> GetUpvoteCountAsync(int commentId, CancellationToken ct = default)
        {
            return await _db.CommentVotes
                .Where(v => v.CommentId == commentId && v.VoteType == VoteType.Upvote)
                .CountAsync(ct);
        }

        public async Task<int> GetDownvoteCountAsync(int commentId, CancellationToken ct = default)
        {
            return await _db.CommentVotes
                .Where(v => v.CommentId == commentId && v.VoteType == VoteType.Downvote)
                .CountAsync(ct);
        }

        public async Task AddAsync(CommentVote vote, CancellationToken ct = default)
        {
            await _db.CommentVotes.AddAsync(vote, ct);
        }

        public Task UpdateAsync(CommentVote vote, CancellationToken ct = default)
        {
            _db.CommentVotes.Update(vote);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(CommentVote vote, CancellationToken ct = default)
        {
            _db.CommentVotes.Remove(vote);
            return Task.CompletedTask;
        }
    }
}
