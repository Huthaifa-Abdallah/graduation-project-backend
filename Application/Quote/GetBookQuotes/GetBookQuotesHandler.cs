using Application.Abstractions;
using Application.Quote.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Quote.GetBookQuotes
{
    public class GetBookQuotesHandler
    {
        private readonly IQuoteRepository _repo;

        public GetBookQuotesHandler(IQuoteRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<QuoteResponse>> Handle(int bookId, CancellationToken ct)
        {
            var quotes = await _repo.GetByBookIdAsync(bookId, ct);

            return quotes
                .Where(q => q.IsPublic)
                .Select(q => new QuoteResponse(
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
