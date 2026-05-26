using Application.Abstractions;
using Application.Exceptions;
using Application.Quote.Common;
using System.Threading;
using System.Threading.Tasks;

using QuoteEntity = Domain.Entities.Quote.Quote;

namespace Application.Quote.AddQuote
{
    public class AddQuoteHandler
    {
        private readonly IQuoteRepository _repo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBookRepository _bookRepo;
        private readonly IReaderProfileRepository _readerRepo;

        public AddQuoteHandler(IQuoteRepository repo, IBookRepository bookRepo, IReaderProfileRepository readerRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
            _bookRepo = bookRepo;
            _readerRepo = readerRepo;
        }

        public async Task<QuoteResponse> Handle(AddQuoteRequest request, CancellationToken ct)
        {
            // Validate reader exists
            var reader = await _readerRepo.GetByIdAsync(request.ReaderProfileId, ct);
            if (reader is null)
                throw new NotFoundException("Reader profile not found.");

            // Validate book exists and is published
            var book = await _bookRepo.GetByIdWithDetailsAsync(request.BookId, ct);
            if (book is null || !book.IsPublished)
                throw new NotFoundException("Book not found or not published.");

            var quote = new QuoteEntity(
                request.ReaderProfileId,
                request.BookId,
                request.Content,
                request.PageNumber,
                request.IsPublic
            );

            await _repo.AddAsync(quote, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return new QuoteResponse(
                quote.Id,
                quote.BookId,
                book.Title,
                book.CategoryId,
                book.Category?.Name ?? "Unknown Category",
                quote.ReaderProfileId,
                quote.Content,
                quote.PageNumber,
                quote.IsPublic,
                quote.CreatedAt
            );
        }
    }
}
