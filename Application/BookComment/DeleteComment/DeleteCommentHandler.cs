using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.BookComment.DeleteComment
{
    public class DeleteCommentHandler
    {
        private readonly IBookCommentRepository _commentRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCommentHandler(
            IBookCommentRepository commentRepo,
            IReaderProfileRepository readerRepo,
            IUnitOfWork unitOfWork)
        {
            _commentRepo = commentRepo;
            _readerRepo = readerRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteCommentRequest request, CancellationToken ct)
        {
            var comment = await _commentRepo.GetByIdAsync(request.CommentId, ct);
            if (comment == null)
                throw new NotFoundException("Comment not found.");

            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader == null || comment.ReaderProfileId != reader.Id)
                throw new ForbiddenAccessException("You can only delete your own comments.");

            await _commentRepo.DeleteAsync(comment, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
