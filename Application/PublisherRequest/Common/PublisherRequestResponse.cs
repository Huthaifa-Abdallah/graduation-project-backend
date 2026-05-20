using System;
using Domain.Entities.PublisherRequest;

namespace Application.PublisherRequest.Common
{
    public record PublisherRequestResponse(
        int Id,
        int AuthorProfileId,
        string AuthorName,
        string Type,
        string RequestMessage,
        PublisherRequestStatus Status,
        string? AdminNotes,
        int? ReviewedByAdminId,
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
