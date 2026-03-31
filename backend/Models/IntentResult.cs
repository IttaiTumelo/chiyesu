namespace CBUChatbot.Api.Models;

public class IntentResult
{
    public string Intent { get; set; } = string.Empty;
    public string AgentType { get; set; } = string.Empty; // "academic", "administrative", "fallback"
    public double Confidence { get; set; }
}
