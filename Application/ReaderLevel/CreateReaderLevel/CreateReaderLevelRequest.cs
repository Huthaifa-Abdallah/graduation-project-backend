namespace Application.ReaderLevel.CreateReaderLevel
{
    public record CreateReaderLevelRequest(
        int LevelNumber,
        string Name,
        string? Description,
        string? IconUrl,
        int MinTokens,
        int? MaxTokens,
        bool IsDefault
    );
}
