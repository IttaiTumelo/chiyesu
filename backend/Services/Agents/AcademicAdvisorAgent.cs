using CBUChatbot.Api.Models;

namespace CBUChatbot.Api.Services.Agents;

public class AcademicAdvisorAgent : IAgent
{
    private readonly KnowledgeBaseService _knowledgeBaseService;

    public AcademicAdvisorAgent(KnowledgeBaseService knowledgeBaseService)
    {
        _knowledgeBaseService = knowledgeBaseService;
    }

    public string AgentType => "academic";

    public string HandleQuery(string userMessage, string intent, ConversationSession session)
    {
        var entries = _knowledgeBaseService.SearchEntries("academic", userMessage);

        if (entries.Count == 0)
        {
            return "I'm sorry, I couldn't find specific academic information related to your query. " +
                   "Please contact the SICT departmental office or your Academic Advisor for more detailed assistance.";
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
            "course_selection" => "exam guidelines, academic progression requirements",
            "exam_guidelines" => "supplementary exams, academic standing requirements",
            "academic_progression" => "course selection, academic advisor consultation",
            _ => ""
        };

        return suggestions;
    }
}
