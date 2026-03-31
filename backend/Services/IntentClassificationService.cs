using CBUChatbot.Api.Models;

namespace CBUChatbot.Api.Services;

public class IntentClassificationService
{
    private static readonly Dictionary<string, (string Intent, string Agent)> IntentPatterns = new()
    {
        // Academic intents
        { "course", ("course_selection", "academic") },
        { "courses", ("course_selection", "academic") },
        { "subject", ("course_selection", "academic") },
        { "module", ("course_selection", "academic") },
        { "elective", ("course_selection", "academic") },
        { "credit", ("course_selection", "academic") },
        { "course registration", ("course_selection", "academic") },
        { "course load", ("course_selection", "academic") },
        { "exam", ("exam_guidelines", "academic") },
        { "examination", ("exam_guidelines", "academic") },
        { "test", ("exam_guidelines", "academic") },
        { "supplementary", ("exam_guidelines", "academic") },
        { "resit", ("exam_guidelines", "academic") },
        { "retake", ("exam_guidelines", "academic") },
        { "fail exam", ("exam_guidelines", "academic") },
        { "failed", ("exam_guidelines", "academic") },
        { "gpa", ("academic_progression", "academic") },
        { "grade", ("academic_progression", "academic") },
        { "progression", ("academic_progression", "academic") },
        { "probation", ("academic_progression", "academic") },
        { "academic standing", ("academic_progression", "academic") },
        { "semester start", ("academic_progression", "academic") },
        { "semester end", ("academic_progression", "academic") },
        { "academic calendar", ("academic_progression", "academic") },
        { "advisor", ("academic_progression", "academic") },
        { "mentorship", ("academic_progression", "academic") },
        { "academic help", ("academic_progression", "academic") },

        // Administrative intents
        { "register", ("registration_procedure", "administrative") },
        { "registration", ("registration_procedure", "administrative") },
        { "enroll", ("registration_procedure", "administrative") },
        { "admission", ("registration_procedure", "administrative") },
        { "documents", ("registration_procedure", "administrative") },
        { "late registration", ("registration_procedure", "administrative") },
        { "tuition", ("tuition_fees", "administrative") },
        { "fees", ("tuition_fees", "administrative") },
        { "payment", ("tuition_fees", "administrative") },
        { "pay", ("tuition_fees", "administrative") },
        { "cost", ("tuition_fees", "administrative") },
        { "scholarship", ("tuition_fees", "administrative") },
        { "bursary", ("tuition_fees", "administrative") },
        { "financial aid", ("tuition_fees", "administrative") },
        { "sponsor", ("tuition_fees", "administrative") },
        { "accommodation", ("accommodation", "administrative") },
        { "hostel", ("accommodation", "administrative") },
        { "housing", ("accommodation", "administrative") },
        { "room", ("accommodation", "administrative") },
        { "dormitory", ("accommodation", "administrative") },
        { "residence", ("accommodation", "administrative") },
        { "where to stay", ("accommodation", "administrative") },
        { "off-campus", ("accommodation", "administrative") },
        { "on-campus", ("accommodation", "administrative") }
    };

    public IntentResult ClassifyIntent(string userMessage, ConversationSession? session = null)
    {
        var messageLower = userMessage.ToLowerInvariant();
        var scores = new Dictionary<(string Intent, string Agent), double>();

        // Score each pattern against the input
        foreach (var (pattern, intentAgent) in IntentPatterns)
        {
            if (messageLower.Contains(pattern))
            {
                var weight = pattern.Contains(' ') ? 3.0 : 1.5; // Multi-word patterns get higher weight
                if (!scores.ContainsKey(intentAgent))
                    scores[intentAgent] = 0;
                scores[intentAgent] += weight;
            }
        }

        // Context-awareness: boost the last agent's domain if the query is ambiguous
        if (session?.LastAgent != null && session.LastIntent != null)
        {
            var contextKeywords = new[] { "how", "what", "when", "where", "tell me more", "also", "and", "it" };
            var isAmbiguous = contextKeywords.Any(k => messageLower.Contains(k)) && scores.Count == 0;

            if (isAmbiguous || scores.Count == 0)
            {
                var contextIntent = (session.LastIntent, session.LastAgent);
                if (!scores.ContainsKey(contextIntent))
                    scores[contextIntent] = 0;
                scores[contextIntent] += 2.0;
            }
        }

        if (scores.Count == 0)
        {
            return new IntentResult
            {
                Intent = "unknown",
                AgentType = "fallback",
                Confidence = 0
            };
        }

        var best = scores.OrderByDescending(x => x.Value).First();
        var maxScore = best.Value;
        var totalScore = scores.Values.Sum();

        return new IntentResult
        {
            Intent = best.Key.Intent,
            AgentType = best.Key.Agent,
            Confidence = totalScore > 0 ? maxScore / totalScore : 0
        };
    }
}
