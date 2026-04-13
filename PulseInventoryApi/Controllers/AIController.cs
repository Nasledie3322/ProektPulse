using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PulseInventoryApi.Infrastructure.Responses;
using PulseInventoryApi.Services;

namespace PulseInventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AIController : ControllerBase
{
    private readonly AIService _aiService;

    public AIController(AIService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] AIChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest("Сообщение не может быть пустым");

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var userRole = User.FindFirstValue(ClaimTypes.Role) ?? "User";

        var response = await _aiService.ProcessQuestionAsync(request.Message, request.History, userRole, userId);
        return Ok(ApiResponse.Ok(new { response }));
    }
}

public class ChatMessageDto
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class AIChatRequest
{
    public string Message { get; set; } = string.Empty;
    public List<ChatMessageDto> History { get; set; } = new();
}
