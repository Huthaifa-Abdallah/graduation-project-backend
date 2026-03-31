namespace Application.Review.UpsertReview
{
    public record UpsertBookReviewRequest(
        int UserId,
        int BookId,
        decimal Rating,
        string? ReviewText
    );
}
