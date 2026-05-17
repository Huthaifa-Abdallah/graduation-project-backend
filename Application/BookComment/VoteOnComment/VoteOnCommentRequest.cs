namespace Application.BookComment.VoteOnComment
{
    public record VoteOnCommentRequest(
        int UserId,
        int CommentId,
        byte VoteType
    );
}
