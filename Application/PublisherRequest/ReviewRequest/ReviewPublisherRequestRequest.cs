namespace Application.PublisherRequest.ReviewRequest
{
    public record ReviewPublisherRequestRequest(
        int AdminId,
        bool IsApproved,
        string? AdminNotes = null
    );
}
