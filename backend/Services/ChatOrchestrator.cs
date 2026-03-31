using CBUChatbot.Api.Models;
using CBUChatbot.Api.Services.Agents;

namespace CBUChatbot.Api.Services;

public class ChatOrchestrator
{
    private readonly IntentClassificationService _keywordClassifier;
    private readonly HuggingFaceService _huggingFace;
    private readonly ConversationManager _conversationManager;
    private readonly Dictionary<string, IAgent> _agents;
    private readonly ILogger<ChatOrchestrator> _logger;

    public ChatOrchestrator(
        IntentClassificationService keywordClassifier,
        HuggingFaceService huggingFace,
        ConversationManager conversationManager,
        IEnumerable<IAgent> agents,
        ILogger<ChatOrchestrator> logger)
    {
        _keywordClassifier = keywordClassifier;
        _huggingFace = huggingFace;
        _conversationManager = conversationManager;
        _agents = agents.ToDictionary(a => a.AgentType);
        _logger = logger;
    }

    public async Task<ChatResponse> ProcessMessageAsync(ChatRequest request)
    {
        var session = _conversationManager.GetOrCreateSession(request.SessionId);

        // Pre-process input
        var cleanedMessage = PreprocessInput(request.Message);

        // Add user message to conversation history
        _conversationManager.AddMessage(request.SessionId, new ChatMessage
        {
            Role = "user",
            Content = request.Message,
            Timestamp = DateTime.UtcNow
        });

        // Classify intent — try Hugging Face first, fall back to keywords
        var intentResult = await ClassifyWithFallbackAsync(cleanedMessage, session);

        _logger.LogInformation(
            "Session {SessionId}: Intent={Intent}, Agent={Agent}, Confidence={Confidence:F2}, Source={Source}",
            request.SessionId, intentResult.Intent, intentResult.AgentType, intentResult.Confidence,
            intentResult.Source);

        // Route to appropriate agent
        var agent = _agents.GetValueOrDefault(intentResult.AgentType)
                    ?? _agents["fallback"];

        var responseMessage = agent.HandleQuery(cleanedMessage, intentResult.Intent, session);

        // Update session context
        _conversationManager.UpdateSessionContext(request.SessionId, intentResult.AgentType, intentResult.Intent);

        // Add assistant response to conversation history
        _conversationManager.AddMessage(request.SessionId, new ChatMessage
        {
            Role = "assistant",
            Content = responseMessage,
            Agent = intentResult.AgentType,
            Timestamp = DateTime.UtcNow
        });

        return new ChatResponse
        {
            Message = responseMessage,
            Agent = intentResult.AgentType,
            Intent = intentResult.Intent,
            SessionId = request.SessionId,
            Timestamp = DateTime.UtcNow
        };
    }

    private async Task<ClassificationResult> ClassifyWithFallbackAsync(string message, ConversationSession session)
    {
        // Try Hugging Face API first
        if (_huggingFace.IsConfigured)
        {
            var hfResult = await _huggingFace.ClassifyAsync(message);
            if (hfResult is not null && hfResult.Confidence >= 0.4)
            {
                return new ClassificationResult
                {
                    Intent = hfResult.Intent,
                    AgentType = hfResult.AgentType,
                    Confidence = hfResult.Confidence,
                    Source = "huggingface"
                };
            }

            _logger.LogDebug("HuggingFace confidence too low ({Confidence:F2}), falling back to keywords",
                hfResult?.Confidence ?? 0);
        }

        // Fall back to keyword-based classification
        var keywordResult = _keywordClassifier.ClassifyIntent(message, session);
        return new ClassificationResult
        {
            Intent = keywordResult.Intent,
            AgentType = keywordResult.AgentType,
            Confidence = keywordResult.Confidence,
            Source = "keyword"
        };
    }

    private static string PreprocessInput(string input)
    {
        var cleaned = new string(input
            .Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c is '?' or '.' or ',' or '\'' or '-')
            .ToArray());

        return cleaned.Trim();
    }

    private class ClassificationResult
    {
        public string Intent { get; init; } = "";
        public string AgentType { get; init; } = "";
        public double Confidence { get; init; }
        public string Source { get; init; } = "";
    }
}
