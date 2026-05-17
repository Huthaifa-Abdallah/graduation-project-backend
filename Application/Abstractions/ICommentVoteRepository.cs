using Domain.Entities.BookComment;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface ICommentVoteRepository
    {
        Task<CommentVote?> GetVoteAsync(int commentId, int readerProfileId, CancellationToken ct = default);
        Task<int> GetUpvoteCountAsync(int commentId, CancellationToken ct = default);
        Task<int> GetDownvoteCountAsync(int commentId, CancellationToken ct = default);
        Task AddAsync(CommentVote vote, CancellationToken ct = default);
        Task UpdateAsync(CommentVote vote, CancellationToken ct = default);
        Task DeleteAsync(CommentVote vote, CancellationToken ct = default);
    }
}
