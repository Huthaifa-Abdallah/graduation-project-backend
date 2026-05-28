using System;

namespace Application.BookComment.Common
{
    public record CommentResponse(
        int Id,
        int BookId,
        int ReaderProfileId,
        int UserId,
        string ReaderName,
        string Body,
        bool IsSpoiler,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        int UpvoteCount,
        int DownvoteCount,
        byte? CurrentUserVote // 0 = Upvote, 1 = Downvote, null = none
    );
}
