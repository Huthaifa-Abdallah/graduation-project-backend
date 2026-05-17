using Application.Abstractions;

namespace Application.AI.ChatWithOwl;

public class ChatWithOwlHandler
{
    private readonly IAiChatService _aiChatService;

    public ChatWithOwlHandler(IAiChatService aiChatService)
    {
        _aiChatService = aiChatService;
    }

    public async Task<ChatWithOwlResponse> Handle(ChatWithOwlRequest request, CancellationToken ct)
    {
        // Map request history DTOs to the shared ChatMessage record
        var history = request.History?
            .Select(h => new ChatMessage(h.Role, h.Content))
            .ToList();

        var reply = await _aiChatService.AskAsync(request.Message, history, ct);

        return new ChatWithOwlResponse(reply);
    }
}
