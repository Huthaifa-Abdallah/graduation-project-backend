using Application.Abstractions;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Quote.GetAuthorQuotesStats
{
    public class GetAuthorQuotesStatsHandler
    {
        private readonly IQuoteRepository _quoteRepo;

        public GetAuthorQuotesStatsHandler(IQuoteRepository quoteRepo)
        {
            _quoteRepo = quoteRepo;
        }

        public async Task<AuthorQuotesStatsResponse> Handle(int authorId, CancellationToken ct)
        {
            var bookQuoteCounts = await _quoteRepo.GetAuthorBooksQuoteCountsAsync(authorId, ct);
            var totalQuotesCount = bookQuoteCounts.Sum(x => x.QuotesCount);

            return new AuthorQuotesStatsResponse(totalQuotesCount, bookQuoteCounts);
        }
    }
}
