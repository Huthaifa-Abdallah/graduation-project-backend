namespace Application.ReaderLevel.UpdateReaderLevel
{
    public record UpdateReaderLevelRequest(
        int LevelNumber,
        string Name,
        string? Description,
        string? IconUrl,
        int MinTokens,
        int? MaxTokens
    );
}
