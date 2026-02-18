using Microsoft.AspNetCore.Mvc;
using ChatService.Services;

namespace ChatService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatServiceController : ControllerBase
{
    private readonly IChatService _chatService;
    private readonly IAnthropicService _anthropicService;
    private readonly ILogger<ChatServiceController> _logger;

    public ChatServiceController(
        IChatService chatService,
        IAnthropicService anthropicService,
        ILogger<ChatServiceController> logger)
    {
        _chatService = chatService;
        _anthropicService = anthropicService;
        _logger = logger;
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        _logger.LogInformation("Health check called");
        return Ok(new { status = "healthy", service = "ChatService" });
    }

    /// <summary>
    /// Send a chat message
    /// </summary>
    [HttpPost("messages")]
    public async Task<IActionResult> SendMessage([FromBody] object message)
    {
        try
        {
            _logger.LogInformation("Sending chat message");
            // Implementation will depend on IChatService methods
            return Ok(new { success = true, message = "Message processed" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    /// <summary>
    /// Get chat history
    /// </summary>
    [HttpGet("history/{conversationId}")]
    public async Task<IActionResult> GetChatHistory(string conversationId)
    {
        try
        {
            _logger.LogInformation("Fetching chat history for conversation: {ConversationId}", conversationId);
            // Implementation will depend on IChatService methods
            return Ok(new { conversationId = conversationId, messages = new List<object>() });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching chat history");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
