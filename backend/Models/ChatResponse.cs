namespace CBUChatbot.Api.Models;

public class ChatResponse
{
    public string Message { get; set; } = string.Empty;
    public string Agent { get; set; } = string.Empty; // "academic", "administrative", or "fallback"
    public string Intent { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
