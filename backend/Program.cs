using CBUChatbot.Api.Services;
using CBUChatbot.Api.Services.Agents;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// CORS — allow the React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Register application services
builder.Services.AddSingleton<KnowledgeBaseService>();
builder.Services.AddSingleton<IntentClassificationService>();
builder.Services.AddSingleton<HuggingFaceService>();
builder.Services.AddSingleton<ConversationManager>();
builder.Services.AddSingleton<IAgent, AcademicAdvisorAgent>();
builder.Services.AddSingleton<IAgent, AdministrativeAgent>();
builder.Services.AddSingleton<IAgent, FallbackAgent>();
builder.Services.AddSingleton<ChatOrchestrator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowFrontend");
app.MapControllers();

app.Run();
