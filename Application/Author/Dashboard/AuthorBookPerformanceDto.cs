namespace Application.Author.Dashboard
{
    public record AuthorBookPerformanceDto(
        int Id,
        string Title,
        int Views,
        int Reads,
        decimal AverageRating,
        int RatingsCount,
        int TotalReviewsWithText
    );
}
