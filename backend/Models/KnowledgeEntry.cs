namespace CBUChatbot.Api.Models;

public class KnowledgeEntry
{
    public string Id { get; set; } = string.Empty;
    public string Intent { get; set; } = string.Empty;
    public List<string> Keywords { get; set; } = [];
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class KnowledgeBase
{
    public string Domain { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<KnowledgeEntry> Entries { get; set; } = [];
}
