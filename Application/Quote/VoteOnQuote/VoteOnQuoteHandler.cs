using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.BookComment;
using Domain.Entities.Quote;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Quote.VoteOnQuote
{
    public class VoteOnQuoteHandler
    {
        private readonly IQuoteRepository _quoteRepo;
        private readonly IQuoteVoteRepository _voteRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IUnitOfWork _unitOfWork;

        public VoteOnQuoteHandler(
            IQuoteRepository quoteRepo,
            IQuoteVoteRepository voteRepo,
            IReaderProfileRepository readerRepo,
            IUnitOfWork unitOfWork)
        {
            _quoteRepo = quoteRepo;
            _voteRepo = voteRepo;
            _readerRepo = readerRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(VoteOnQuoteRequest request, CancellationToken ct)
        {
            var quote = await _quoteRepo.GetByIdAsync(request.QuoteId, ct);
            if (quote == null)
                throw new NotFoundException("Quote not found.");

            if (request.VoteType != 0 && request.VoteType != 1)
                throw new System.ArgumentException("Invalid vote type.");

            var requestedVoteType = (VoteType)request.VoteType;

            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader == null)
                throw new NotFoundException("Reader profile not found.");

            var existingVote = await _voteRepo.GetVoteAsync(request.QuoteId, reader.Id, ct);

            if (existingVote == null)
            {
                // Add new vote
                var newVote = new QuoteVote(request.QuoteId, reader.Id, requestedVoteType);
                await _voteRepo.AddAsync(newVote, ct);
            }
            else if (existingVote.VoteType == requestedVoteType)
            {
                // Same vote -> undo/remove
                await _voteRepo.DeleteAsync(existingVote, ct);
            }
            else
            {
                // Different vote -> switch
                existingVote.SwitchVote(requestedVoteType);
                await _voteRepo.UpdateAsync(existingVote, ct);
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
