using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sunqar.Core.Interfaces;

namespace Sunqar.Api.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize] // Только авторизованные пользователи могут использовать AI
public class AiController : ControllerBase
{
    private readonly IAiAssistantService _aiAssistantService;
    private readonly ILogger<AiController> _logger;

    public AiController(IAiAssistantService aiAssistantService, ILogger<AiController> logger)
    {
        _aiAssistantService = aiAssistantService;
        _logger = logger;
    }

    // Это действие (action), а не ресурс (resource), поэтому POST - лучший выбор.
    [HttpPost("lessons/{lessonId:guid}/generate-task")]
    public async Task<IActionResult> GenerateTask(Guid lessonId)
    {
        try
        {
            var result = await _aiAssistantService.GenerateTaskForLessonAsync(lessonId);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Attempted to generate task for a non-existent lesson or prompt. LessonId: {LessonId}", lessonId);
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "An error occurred while communicating with the AI service. LessonId: {LessonId}", lessonId);
            return StatusCode(503, new { message = "The AI service is temporarily unavailable. Please try again later." }); // 503 Service Unavailable
        }
    }
}