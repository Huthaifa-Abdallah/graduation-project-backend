namespace Application.Review.GetBookReviews
{
    public record GetBookReviewsRequest(
        int BookId,
        int PageNumber = 1,
        int PageSize = 10
    );
}
