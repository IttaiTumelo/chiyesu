using CBUChatbot.Api.Models;

namespace CBUChatbot.Api.Services.Agents;

public class AdministrativeAgent : IAgent
{
    private readonly KnowledgeBaseService _knowledgeBaseService;

    public AdministrativeAgent(KnowledgeBaseService knowledgeBaseService)
    {
        _knowledgeBaseService = knowledgeBaseService;
    }

    public string AgentType => "administrative";

    public string HandleQuery(string userMessage, string intent, ConversationSession session)
    {
        var entries = _knowledgeBaseService.SearchEntries("administrative", userMessage);

        if (entries.Count == 0)
        {
            return "I'm sorry, I couldn't find specific administrative information related to your query. " +
                   "Please contact the CBU Registry or the Dean of Students office for further assistance.";
        }

        var bestMatch = entries[0];
        var response = bestMatch.Answer;

        // Add contextual follow-up suggestions
        var suggestions = GetFollowUpSuggestions(intent, entries);
        if (suggestions.Length > 0)
        {
            response += $"\n\nYou might also want to know about: {suggestions}";
        }

        return response;
    }

    private static string GetFollowUpSuggestions(string intent, List<KnowledgeEntry> entries)
    {
        var suggestions = intent switch
        {
            "registration_procedure" => "required documents, tuition fee payment",
            "tuition_fees" => "payment deadlines, scholarship options",
            "accommodation" => "off-campus options, accommodation rules and policies",
            _ => ""
        };

        return suggestions;
    }
}
