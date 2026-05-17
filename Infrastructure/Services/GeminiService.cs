using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Application.Abstractions;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services;

/// <summary>
/// Calls the Google Gemini API (gemini-1.5-flash) to power Owl AI chat.
/// Free tier: 1500 req/day, 60 req/min — more than enough for a graduation project.
/// </summary>
public class GeminiService : IAiChatService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _apiKey;
    private readonly string _model;

    private const string SystemPrompt =
        "You are Owl, an intelligent and friendly AI reading assistant for WebConnect — " +
        "a book platform for readers and authors. " +
        "Help users with book recommendations, reading tips, literary analysis, and general book-related questions. " +
        "Keep your answers concise, warm, and helpful. " +
        "If a question is completely unrelated to books or reading, politely redirect the conversation back to books.";

    public GeminiService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _apiKey = configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException("Gemini:ApiKey is not configured.");
        _model = configuration["Gemini:Model"] ?? "gemini-1.5-flash";
    }

    public async Task<string> AskAsync(string message, IEnumerable<ChatMessage>? history, CancellationToken ct)
    {
        var client = _httpClientFactory.CreateClient("Gemini");

        // Build the contents array: system instruction + history + current message
        var contents = new List<object>();

        // Prepend history turns
        if (history is not null)
        {
            foreach (var msg in history)
            {
                contents.Add(new
                {
                    role = msg.Role.ToLower() == "assistant" ? "model" : msg.Role, // map "assistant" to "model" for Gemini
                    parts = new[] { new { text = msg.Content } }
                });
            }
        }

        // Add the current user message
        contents.Add(new
        {
            role = "user",
            parts = new[] { new { text = message } }
        });

        var requestBody = new
        {
            system_instruction = new
            {
                parts = new[] { new { text = SystemPrompt } }
            },
            contents
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(url, content, ct);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException(
                $"Gemini API returned {response.StatusCode}: {errorBody}");
        }

        using var responseStream = await response.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(responseStream, cancellationToken: ct);

        // Navigate: candidates[0].content.parts[0].text
        var text = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return text ?? "I'm sorry, I couldn't generate a response. Please try again.";
    }
}
