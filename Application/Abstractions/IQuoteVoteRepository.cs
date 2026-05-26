using Domain.Entities.BookComment;
using Domain.Entities.Quote;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IQuoteVoteRepository
    {
        Task<QuoteVote?> GetVoteAsync(int quoteId, int readerProfileId, CancellationToken ct = default);
        Task<int> GetUpvoteCountAsync(int quoteId, CancellationToken ct = default);
        Task<int> GetDownvoteCountAsync(int quoteId, CancellationToken ct = default);
        Task AddAsync(QuoteVote vote, CancellationToken ct = default);
        Task UpdateAsync(QuoteVote vote, CancellationToken ct = default);
        Task DeleteAsync(QuoteVote vote, CancellationToken ct = default);
    }
}
