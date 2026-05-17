namespace Application.BookComment.DeleteComment
{
    public record DeleteCommentRequest(
        int UserId,
        int CommentId
    );
}
