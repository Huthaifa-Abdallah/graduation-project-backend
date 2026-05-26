using Application.Abstractions;
using Application.Quote.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Quote.GetMyQuotes
{
    public class GetMyQuotesHandler
    {
        private readonly IQuoteRepository _repo;

        public GetMyQuotesHandler(IQuoteRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<QuoteResponse>> Handle(int readerProfileId, CancellationToken ct)
        {
            var quotes = await _repo.GetByReaderProfileIdAsync(readerProfileId, ct);

            return quotes.Select(q => new QuoteResponse(
                q.Id,
                q.BookId,
                q.Book.Title,
                q.Book.CategoryId,
                q.Book.Category?.Name ?? "Unknown Category",
                q.ReaderProfileId,
                q.Content,
                q.PageNumber,
                q.IsPublic,
                q.CreatedAt
            )).ToList();
        }
    }
}
