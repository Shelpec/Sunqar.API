using Sunqar.Core.DTOs;

namespace Sunqar.Core.Interfaces;

public interface ILessonService
{
    Task<IEnumerable<LessonSummaryDto>> GetLessonsForCourseAsync(Guid courseId);
    Task<LessonDetailsDto?> GetLessonByIdAsync(Guid lessonId);
    Task<LessonDetailsDto> CreateLessonAsync(Guid courseId, LessonCreateDto lessonDto);
    Task<bool> UpdateLessonAsync(Guid lessonId, LessonUpdateDto lessonDto);
    Task<bool> DeleteLessonAsync(Guid lessonId);
}