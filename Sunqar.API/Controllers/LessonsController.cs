using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sunqar.Core.DTOs;
using Sunqar.Core.Interfaces;

namespace Sunqar.Api.Controllers;

[ApiController]
[Route("api/courses/{courseId:guid}/lessons")] // Вложенный маршрут
public class LessonsController : ControllerBase
{
    private readonly ILessonService _lessonService;

    public LessonsController(ILessonService lessonService)
    {
        _lessonService = lessonService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetForCourse(Guid courseId)
    {
        var lessons = await _lessonService.GetLessonsForCourseAsync(courseId);
        return Ok(lessons);
    }

    // Маршрут для получения конкретного урока будет выглядеть так:
    // GET api/lessons/{lessonId} (сделаем его отдельным для простоты)
    // Либо можно было сделать GET api/courses/{courseId}/lessons/{lessonId}
    // Здесь мы создаем отдельный, более простой контроллер для этого.

    [HttpPost]
    [Authorize(Roles = "Moderator")]
    public async Task<IActionResult> Create(Guid courseId, LessonCreateDto lessonDto)
    {
        try
        {
            var newLesson = await _lessonService.CreateLessonAsync(courseId, lessonDto);
            // Возвращаем ссылку на эндпоинт, где можно получить созданный ресурс
            return CreatedAtAction(
                nameof(LessonsStandaloneController.GetById),
                "LessonsStandalone", // Имя другого контроллера
                new { lessonId = newLesson.Id },
                newLesson);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}

// Отдельный контроллер для операций с одним уроком по его ID.
// Это упрощает маршрутизацию и разделяет ответственность.
[ApiController]
[Route("api/lessons")]
public class LessonsStandaloneController : ControllerBase
{
    private readonly ILessonService _lessonService;

    public LessonsStandaloneController(ILessonService lessonService)
    {
        _lessonService = lessonService;
    }

    [HttpGet("{lessonId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid lessonId)
    {
        var lesson = await _lessonService.GetLessonByIdAsync(lessonId);
        return lesson == null ? NotFound() : Ok(lesson);
    }

    [HttpPut("{lessonId:guid}")]
    [Authorize(Roles = "Moderator")]
    public async Task<IActionResult> Update(Guid lessonId, LessonUpdateDto lessonDto)
    {
        var result = await _lessonService.UpdateLessonAsync(lessonId, lessonDto);
        return result ? NoContent() : NotFound();
    }

    [HttpDelete("{lessonId:guid}")]
    [Authorize(Roles = "Moderator")]
    public async Task<IActionResult> Delete(Guid lessonId)
    {
        var result = await _lessonService.DeleteLessonAsync(lessonId);
        return result ? NoContent() : NotFound();
    }
}