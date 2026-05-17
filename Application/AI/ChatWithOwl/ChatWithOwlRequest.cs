namespace Application.AI.ChatWithOwl;

public record ChatWithOwlRequest(
    string Message,
    List<ChatMessageDto>? History
);

public record ChatMessageDto(string Role, string Content);

public record ChatWithOwlResponse(string Reply);
