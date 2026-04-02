namespace Application.Review.DeleteBookReview
{
    public record DeleteBookReviewRequest(
        int UserId,
        int BookId
    );
}
