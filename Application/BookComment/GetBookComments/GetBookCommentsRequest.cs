namespace Application.BookComment.GetBookComments
{
    public record GetBookCommentsRequest(
        int BookId,
        int? CurrentUserId,
        int PageNumber = 1,
        int PageSize = 10
    );
}
