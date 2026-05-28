namespace Application.BookComment.SubmitComment
{
    public record SubmitCommentRequest(
        int UserId,
        int BookId,
        string Body,
        bool IsSpoiler = false
    );
}
