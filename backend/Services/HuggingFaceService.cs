using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CBUChatbot.Api.Services;

public class HuggingFaceService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly ILogger<HuggingFaceService> _logger;

    private static readonly string[] CandidateLabels =
    [
        "course selection and academic modules",
        "examination rules and assessment",
        "academic progression and GPA requirements",
        "student registration and enrollment",
        "tuition fees and payment",
        "accommodation and housing"
    ];

    private static readonly Dictionary<string, (string Intent, string Agent)> LabelMapping = new()
    {
        { "course selection and academic modules", ("course_selection", "academic") },
        { "examination rules and assessment", ("exam_guidelines", "academic") },
        { "academic progression and GPA requirements", ("academic_progression", "academic") },
        { "student registration and enrollment", ("registration_procedure", "administrative") },
        { "tuition fees and payment", ("tuition_fees", "administrative") },
        { "accommodation and housing", ("accommodation", "administrative") }
    };

    public HuggingFaceService(IConfiguration configuration, ILogger<HuggingFaceService> logger)
    {
        _logger = logger;
        _apiKey = configuration["HuggingFace:ApiKey"] ?? "";
        _model = configuration["HuggingFace:Model"] ?? "facebook/bart-large-mnli";

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://api-inference.huggingface.co"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        if (!string.IsNullOrEmpty(_apiKey))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);
        }
    }

    public bool IsConfigured => !string.IsNullOrEmpty(_apiKey);

    public async Task<HuggingFaceClassification?> ClassifyAsync(string text)
    {
        if (!IsConfigured)
            return null;

        try
        {
            var payload = new
            {
                inputs = text,
                parameters = new
                {
                    candidate_labels = CandidateLabels,
                    multi_label = false
                }
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"/models/{_model}", content);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("HuggingFace API returned {StatusCode}", response.StatusCode);
                return null;
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ZeroShotResponse>(responseJson);

            if (result?.Labels is null || result.Scores is null || result.Labels.Length == 0)
                return null;

            var topLabel = result.Labels[0];
            var topScore = result.Scores[0];

            if (LabelMapping.TryGetValue(topLabel, out var mapping))
            {
                return new HuggingFaceClassification
                {
                    Intent = mapping.Intent,
                    AgentType = mapping.Agent,
                    Confidence = topScore,
                    Label = topLabel
                };
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "HuggingFace API call failed, falling back to keyword matching");
            return null;
        }
    }
}

public class HuggingFaceClassification
{
    public string Intent { get; set; } = "";
    public string AgentType { get; set; } = "";
    public double Confidence { get; set; }
    public string Label { get; set; } = "";
}

file class ZeroShotResponse
{
    [JsonPropertyName("labels")]
    public string[]? Labels { get; set; }

    [JsonPropertyName("scores")]
    public double[]? Scores { get; set; }

    [JsonPropertyName("sequence")]
    public string? Sequence { get; set; }
}
