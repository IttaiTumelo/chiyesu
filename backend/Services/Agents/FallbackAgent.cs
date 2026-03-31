using CBUChatbot.Api.Models;

namespace CBUChatbot.Api.Services.Agents;

public class FallbackAgent : IAgent
{
    public string AgentType => "fallback";

    public string HandleQuery(string userMessage, string intent, ConversationSession session)
    {
        var messageLower = userMessage.ToLowerInvariant().Trim();

        // Handle greetings
        if (IsGreeting(messageLower))
        {
            return "Hello! Welcome to the CBU Student Assistant. I'm here to help you with:\n\n" +
                   "📚 **Academic queries** — courses, exams, academic progression\n" +
                   "🏛️ **Administrative queries** — registration, tuition fees, accommodation\n\n" +
                   "How can I assist you today?";
        }

        // Handle farewells
        if (IsFarewell(messageLower))
        {
            return "Thank you for using the CBU Student Assistant! If you have more questions in the future, " +
                   "feel free to come back anytime. Good luck with your studies! 🎓";
        }

        // Handle thanks
        if (IsThanks(messageLower))
        {
            return "You're welcome! Is there anything else I can help you with regarding your academic or administrative queries?";
        }

        // Default fallback
        return "I'm sorry, I don't have information about that topic. " +
               "I can help you with:\n\n" +
               "• **Course selection and registration**\n" +
               "• **Examination guidelines**\n" +
               "• **Academic progression requirements**\n" +
               "• **Student registration procedures**\n" +
               "• **Tuition fee information**\n" +
               "• **Accommodation policies**\n\n" +
               "For queries outside these areas, please contact the relevant CBU office directly. " +
               "You can reach the SICT departmental office or the Dean of Students office for further assistance.";
    }

    private static bool IsGreeting(string message)
    {
        var greetings = new[] { "hello", "hi", "hey", "good morning", "good afternoon", "good evening", "greetings", "howdy" };
        return greetings.Any(g => message.StartsWith(g) || message == g);
    }

    private static bool IsFarewell(string message)
    {
        var farewells = new[] { "bye", "goodbye", "see you", "farewell", "thanks bye", "good night" };
        return farewells.Any(f => message.Contains(f));
    }

    private static bool IsThanks(string message)
    {
        var thanks = new[] { "thank", "thanks", "appreciate", "grateful" };
        return thanks.Any(t => message.Contains(t));
    }
}
