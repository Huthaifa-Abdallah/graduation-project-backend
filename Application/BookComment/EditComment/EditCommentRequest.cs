namespace Application.BookComment.EditComment
{
    public record EditCommentRequest(
        int UserId,
        int CommentId,
        string Body
    );
}
