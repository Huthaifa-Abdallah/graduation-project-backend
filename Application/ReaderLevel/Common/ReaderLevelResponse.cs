namespace Application.ReaderLevel.Common
{
    public record ReaderLevelResponse(
        int Id,
        int LevelNumber,
        string Name,
        string? Description,
        string? IconUrl,
        int MinTokens,
        int? MaxTokens,
        bool IsDefault
    );
}
