using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sunqar.Core.DTOs;
using Sunqar.Core.Interfaces;

namespace Sunqar.Api.Controllers;

[ApiController]
[Route("api/lessons/{lessonId:guid}/prompt")]
[Authorize(Roles = "Moderator")] // Только модераторы могут управлять промптами
public class AiTaskPromptsController : ControllerBase
{
    private readonly IAiTaskPromptService _promptService;

    public AiTaskPromptsController(IAiTaskPromptService promptService)
    {
        _promptService = promptService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(Guid lessonId)
    {
        var prompt = await _promptService.GetPromptForLessonAsync(lessonId);
        return prompt == null ? NotFound() : Ok(prompt);
    }

    // PUT используется для операций "создай или обнови" (Upsert), что идеально для 1-к-1 связи
    [HttpPut]
    public async Task<IActionResult> CreateOrUpdate(Guid lessonId, AiTaskPromptUpsertDto promptDto)
    {
        try
        {
            var result = await _promptService.CreateOrUpdatePromptForLessonAsync(lessonId, promptDto);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(Guid lessonId)
    {
        var result = await _promptService.DeletePromptForLessonAsync(lessonId);
        return result ? NoContent() : NotFound();
    }
}