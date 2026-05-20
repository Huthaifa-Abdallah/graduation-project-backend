namespace Application.PublisherRequest.SubmitRequest
{
    public record SubmitPublisherRequestRequest(
        string Title,
        string EpubFileUrl,
        string? CoverImageUrl,
        string Isbn,
        string Summary,
        int CategoryId,
        int? LanguageId,
        decimal Price,
        int TotalPages,
        string RequestMessage
    );
}
