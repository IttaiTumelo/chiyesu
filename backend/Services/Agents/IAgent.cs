using CBUChatbot.Api.Models;

namespace CBUChatbot.Api.Services.Agents;

public interface IAgent
{
    string AgentType { get; }
    string HandleQuery(string userMessage, string intent, ConversationSession session);
}
