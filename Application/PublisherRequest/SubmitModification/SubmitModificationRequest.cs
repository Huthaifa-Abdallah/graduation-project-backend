namespace Application.PublisherRequest.SubmitModification
{
    public record SubmitModificationRequest(
        int BookId,
        string ModificationDetails
    );
}
