namespace CBUChatbot.Api.Models;

public class ConversationSession
{
    public string SessionId { get; set; } = string.Empty;
    public List<ChatMessage> History { get; set; } = [];
    public string? LastAgent { get; set; }
    public string? LastIntent { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;
}
