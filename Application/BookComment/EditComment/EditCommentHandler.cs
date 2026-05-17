using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.BookComment.EditComment
{
    public class EditCommentHandler
    {
        private readonly IBookCommentRepository _commentRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IUnitOfWork _unitOfWork;

        public EditCommentHandler(
            IBookCommentRepository commentRepo,
            IReaderProfileRepository readerRepo,
            IUnitOfWork unitOfWork)
        {
            _commentRepo = commentRepo;
            _readerRepo = readerRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(EditCommentRequest request, CancellationToken ct)
        {
            var comment = await _commentRepo.GetByIdAsync(request.CommentId, ct);
            if (comment == null)
                throw new NotFoundException("Comment not found.");

            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader == null || comment.ReaderProfileId != reader.Id)
                throw new ForbiddenAccessException("You can only edit your own comments.");

            comment.UpdateBody(request.Body);
            await _commentRepo.UpdateAsync(comment, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
