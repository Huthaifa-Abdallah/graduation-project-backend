using System;

namespace Application.PublisherRequest.GetMyRequests
{
    public record MyPublisherRequestDto(
        int Id,
        string Type,
        int? TargetBookId,
        string RequestMessage,
        string Status,
        string? AdminNotes,
        DateTime CreatedAt,
        DateTime? ReviewedAt,
        // Book metadata (populated for NewBook requests)
        string? BookTitle,
        string? BookEpubFileUrl,
        string? BookCoverImageUrl,
        string? BookIsbn,
        string? BookSummary,
        int? BookCategoryId,
        int? BookLanguageId,
        decimal? BookPrice,
        int? BookTotalPages
    );
}
