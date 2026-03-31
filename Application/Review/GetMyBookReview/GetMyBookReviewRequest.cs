namespace Application.Review.GetMyBookReview
{
    public record GetMyBookReviewRequest(
        int UserId,
        int BookId
    );
}
