using Application.Abstractions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Quote.DeleteQuote
{
    public class DeleteQuoteHandler
    {
        private readonly IQuoteRepository _repo;

        public DeleteQuoteHandler(IQuoteRepository repo)
        {
            _repo = repo;
        }

        public async Task Handle(int quoteId, int readerProfileId, CancellationToken ct)
        {
            var quote = await _repo.GetByIdAsync(quoteId, ct);

            if (quote is null)
                throw new System.InvalidOperationException("Quote not found.");

            // Ensure the requester owns the quote
            if (quote.ReaderProfileId != readerProfileId)
                throw new System.UnauthorizedAccessException("You can only delete your own quotes.");

            _repo.Remove(quote);
            await _repo.SaveChangesAsync(ct);
        }
    }
}API
