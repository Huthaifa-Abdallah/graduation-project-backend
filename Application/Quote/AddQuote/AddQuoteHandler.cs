using Application.Abstractions;
using Application.Quote.Common;
using System.Threading;
using System.Threading.Tasks;

using QuoteEntity = Domain.Entities.Quote.Quote;

namespace Application.Quote.AddQuote
{
    public class AddQuoteHandler
    {
        private readonly IQuoteRepository _repo;
        private readonly IBookRepository _bookRepo;

        public AddQuoteHandler(IQuoteRepository repo, IBookRepository bookRepo)
        {
            _repo = repo;
            _bookRepo = bookRepo;
        }

        public async Task<QuoteResponse> Handle(AddQuoteRequest request, CancellationToken ct)
        {
            // Validate book exists and is published
            var book = await _bookRepo.GetByIdAsync(request.BookId, ct);
            if (book is null || !book.IsPublished)
                throw new System.InvalidOperationException("Book not found or not published.");

            var quote = new QuoteEntity(
                request.ReaderProfileId,
                request.BookId,
                request.Content,
                request.PageNumber,
                request.IsPublic
            );

            await _repo.AddAsync(quote, ct);
            await _repo.SaveChangesAsync(ct);

            return new QuoteResponse(
                quote.Id,
                quote.BookId,
                book.Title,
                quote.ReaderProfileId,
                quote.Content,
                quote.PageNumber,
                quote.IsPublic,
                quote.CreatedAt
            );
        }
    }
}
