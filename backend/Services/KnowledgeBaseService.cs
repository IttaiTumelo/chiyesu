using System.Text.Json;
using CBUChatbot.Api.Models;

namespace CBUChatbot.Api.Services;

public class KnowledgeBaseService
{
    private readonly KnowledgeBase _academicKb;
    private readonly KnowledgeBase _administrativeKb;

    public KnowledgeBaseService(IWebHostEnvironment env)
    {
        var basePath = Path.Combine(env.ContentRootPath, "Data", "KnowledgeBase");
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        _academicKb = JsonSerializer.Deserialize<KnowledgeBase>(
            File.ReadAllText(Path.Combine(basePath, "academic.json")), options)!;

        _administrativeKb = JsonSerializer.Deserialize<KnowledgeBase>(
            File.ReadAllText(Path.Combine(basePath, "administrative.json")), options)!;
    }

    public KnowledgeBase GetAcademicKnowledgeBase() => _academicKb;
    public KnowledgeBase GetAdministrativeKnowledgeBase() => _administrativeKb;

    public List<KnowledgeEntry> SearchEntries(string domain, string query)
    {
        var kb = domain == "academic" ? _academicKb : _administrativeKb;
        var queryLower = query.ToLowerInvariant();
        var queryWords = queryLower.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return kb.Entries
            .Select(entry =>
            {
                var score = 0.0;

                // Check keyword matches
                foreach (var keyword in entry.Keywords)
                {
                    if (queryLower.Contains(keyword.ToLowerInvariant()))
                        score += 3.0;
                    else
                    {
                        foreach (var word in queryWords)
                        {
                            if (keyword.ToLowerInvariant().Contains(word) && word.Length > 2)
                                score += 1.0;
                        }
                    }
                }

                // Check question similarity
                var questionLower = entry.Question.ToLowerInvariant();
                foreach (var word in queryWords)
                {
                    if (questionLower.Contains(word) && word.Length > 2)
                        score += 0.5;
                }

                return new { Entry = entry, Score = score };
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Take(3)
            .Select(x => x.Entry)
            .ToList();
    }
}
