using Application.Abstractions;
using System.Threading;
using System.Threading.Tasks;
using Application.Exceptions;

namespace Application.Quote.DeleteQuote
{
    public class DeleteQuoteHandler
    {
        private readonly IQuoteRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteQuoteHandler(IQuoteRepository repo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
        }

        public async Task Handle(int quoteId, int readerProfileId, CancellationToken ct)
        {
            var quote = await _repo.GetByIdAsync(quoteId, ct);

            if (quote is null)
                throw new NotFoundException(nameof(quote), quoteId);

            // Ensure the requester owns the quote
            if (quote.ReaderProfileId != readerProfileId)
                throw new ForbiddenAccessException("You can only delete your own quotes.");

            _repo.Remove(quote);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
