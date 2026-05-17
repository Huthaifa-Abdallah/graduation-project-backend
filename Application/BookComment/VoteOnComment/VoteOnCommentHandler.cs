using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.BookComment;
using System.Threading;
using System.Threading.Tasks;

namespace Application.BookComment.VoteOnComment
{
    public class VoteOnCommentHandler
    {
        private readonly IBookCommentRepository _commentRepo;
        private readonly ICommentVoteRepository _voteRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IUnitOfWork _unitOfWork;

        public VoteOnCommentHandler(
            IBookCommentRepository commentRepo,
            ICommentVoteRepository voteRepo,
            IReaderProfileRepository readerRepo,
            IUnitOfWork unitOfWork)
        {
            _commentRepo = commentRepo;
            _voteRepo = voteRepo;
            _readerRepo = readerRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(VoteOnCommentRequest request, CancellationToken ct)
        {
            var comment = await _commentRepo.GetByIdAsync(request.CommentId, ct);
            if (comment == null)
                throw new NotFoundException("Comment not found.");

            if (request.VoteType != 0 && request.VoteType != 1)
                throw new System.ArgumentException("Invalid vote type.");

            var requestedVoteType = (VoteType)request.VoteType;

            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader == null)
                throw new NotFoundException("Reader profile not found.");

            var existingVote = await _voteRepo.GetVoteAsync(request.CommentId, reader.Id, ct);

            if (existingVote == null)
            {
                // Add new vote
                var newVote = new CommentVote(request.CommentId, reader.Id, requestedVoteType);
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
