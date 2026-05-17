namespace Application.Abstractions;

public record ChatMessage(string Role, string Content);

public interface IAiChatService
{
    Task<string> AskAsync(string message, IEnumerable<ChatMessage>? history, CancellationToken ct);
}
