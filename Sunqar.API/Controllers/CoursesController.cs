using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sunqar.Core.DTOs;
using Sunqar.Core.Interfaces;

namespace Sunqar.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var courses = await _courseService.GetAllPublishedCoursesAsync();
        return Ok(courses);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
    {
        var course = await _courseService.GetCourseDetailsByIdAsync(id);
        return course == null ? NotFound() : Ok(course);
    }

    [HttpPost]
    [Authorize(Roles = "Moderator")]
    public async Task<IActionResult> Create(CourseCreateDto courseDto)
    {
        var newCourse = await _courseService.CreateCourseAsync(courseDto);
        return CreatedAtAction(nameof(GetById), new { id = newCourse.Id }, newCourse);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Moderator")]
    public async Task<IActionResult> Update(Guid id, CourseUpdateDto courseDto)
    {
        var result = await _courseService.UpdateCourseAsync(id, courseDto);
        return result ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Moderator")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _courseService.DeleteCourseAsync(id);
        return result ? NoContent() : NotFound();
    }
}