using Microsoft.AspNetCore.Mvc;
using CBUChatbot.Api.Models;
using CBUChatbot.Api.Services;

namespace CBUChatbot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly ChatOrchestrator _orchestrator;

    public ChatController(ChatOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpPost("message")]
    public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { error = "Message cannot be empty." });

        if (string.IsNullOrWhiteSpace(request.SessionId))
            request.SessionId = Guid.NewGuid().ToString();

        var response = await _orchestrator.ProcessMessageAsync(request);
        return Ok(response);
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "healthy",
            service = "CBU Chatbot API",
            timestamp = DateTime.UtcNow
        });
    }
}
