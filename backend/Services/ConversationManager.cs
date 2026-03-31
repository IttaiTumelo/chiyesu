using System.Collections.Concurrent;
using CBUChatbot.Api.Models;

namespace CBUChatbot.Api.Services;

public class ConversationManager
{
    private readonly ConcurrentDictionary<string, ConversationSession> _sessions = new();
    private static readonly TimeSpan SessionTimeout = TimeSpan.FromMinutes(30);

    public ConversationSession GetOrCreateSession(string sessionId)
    {
        CleanExpiredSessions();

        return _sessions.GetOrAdd(sessionId, id => new ConversationSession
        {
            SessionId = id,
            CreatedAt = DateTime.UtcNow,
            LastActivityAt = DateTime.UtcNow
        });
    }

    public void AddMessage(string sessionId, ChatMessage message)
    {
        var session = GetOrCreateSession(sessionId);
        session.History.Add(message);
        session.LastActivityAt = DateTime.UtcNow;

        // Keep only the last 20 messages for context
        if (session.History.Count > 20)
            session.History = session.History.Skip(session.History.Count - 20).ToList();
    }

    public void UpdateSessionContext(string sessionId, string agent, string intent)
    {
        var session = GetOrCreateSession(sessionId);
        session.LastAgent = agent;
        session.LastIntent = intent;
    }

    private void CleanExpiredSessions()
    {
        var expiredKeys = _sessions
            .Where(kvp => DateTime.UtcNow - kvp.Value.LastActivityAt > SessionTimeout)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in expiredKeys)
            _sessions.TryRemove(key, out _);
    }
}
