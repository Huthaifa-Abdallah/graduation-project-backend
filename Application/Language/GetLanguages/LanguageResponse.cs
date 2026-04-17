namespace Application.Language.GetLanguages
{
    public record LanguageResponse(
        int Id,
        string Name,
        int BooksCount
    );
}
