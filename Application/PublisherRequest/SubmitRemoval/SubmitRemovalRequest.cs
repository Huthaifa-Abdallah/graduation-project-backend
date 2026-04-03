namespace Application.PublisherRequest.SubmitRemoval
{
    public record SubmitRemovalRequest(
        int BookId,
        string Reason
    );
}
