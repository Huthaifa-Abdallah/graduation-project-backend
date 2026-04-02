namespace Application.PublisherRequest.SubmitRequest
{
    public record SubmitPublisherRequestRequest(
        int AuthorProfileId,
        string RequestMessage
    );
}
