using Sunqar.Core.DTOs;

namespace Sunqar.Core.Interfaces;

public interface ICourseService
{
    Task<IEnumerable<CourseViewDto>> GetAllPublishedCoursesAsync();
    Task<CourseDetailsDto?> GetCourseDetailsByIdAsync(Guid id);
    Task<CourseViewDto> CreateCourseAsync(CourseCreateDto courseDto);
    Task<bool> UpdateCourseAsync(Guid id, CourseUpdateDto courseDto);
    Task<bool> DeleteCourseAsync(Guid id);
}