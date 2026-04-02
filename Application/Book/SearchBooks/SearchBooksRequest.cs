namespace Application.Book.SearchBooks
{
    /// <summary>
    /// Query parameters for the advanced book search endpoint.
    /// </summary>
    /// <param name="SearchTerm">
    ///   Free-text term matched against Title, Description and Author full name.
    ///   Must be at least 2 characters to avoid table-scan on an empty predicate.
    /// </param>
    /// <param name="PageNumber">1-based page index (defaults to 1).</param>
    /// <param name="PageSize">Number of items per page (defaults to 10, capped at 100).</param>
    public record SearchBooksRequest(
        string SearchTerm,
        int? CategoryId = null,
        string? Language = null,
        decimal? MinimumRating = null,
        int PageNumber = 1,
        int PageSize   = 10
    );
}
