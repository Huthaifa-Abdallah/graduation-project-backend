using System;
using Domain.Entities.PublisherRequest;

namespace Application.PublisherRequest.Common
{
    public record PublisherRequestResponse(
        int Id,
        int AuthorProfileId,
        string RequestMessage,
        PublisherRequestStatus Status,
        string? AdminNotes,
        int? ReviewedByAdminId,
        DateTime CreatedAt,
        DateTime? ReviewedAt
    );
}
