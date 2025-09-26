using AutoMapper;
using Sunqar.Core.DTOs;
using Sunqar.Core.Entities;
using Sunqar.Core.Interfaces;

namespace Sunqar.Core.Services;

public class LessonService : ILessonService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public LessonService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<LessonDetailsDto> CreateLessonAsync(Guid courseId, LessonCreateDto lessonDto)
    {
        // Проверяем, существует ли курс, к которому мы добавляем урок
        var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
        if (course == null)
        {
            // В реальном проекте здесь может быть кастомный exception
            throw new KeyNotFoundException($"Course with id {courseId} not found.");
        }

        var lesson = _mapper.Map<Lesson>(lessonDto);
        lesson.CourseId = courseId;

        await _unitOfWork.Lessons.AddAsync(lesson);
        await _unitOfWork.CompleteAsync();

        return _mapper.Map<LessonDetailsDto>(lesson);
    }

    public async Task<bool> DeleteLessonAsync(Guid lessonId)
    {
        var lesson = await _unitOfWork.Lessons.GetByIdAsync(lessonId);
        if (lesson == null) return false;

        _unitOfWork.Lessons.Remove(lesson);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<LessonDetailsDto?> GetLessonByIdAsync(Guid lessonId)
    {
        var lesson = await _unitOfWork.Lessons.GetByIdAsync(lessonId);
        return _mapper.Map<LessonDetailsDto>(lesson);
    }

    public async Task<IEnumerable<LessonSummaryDto>> GetLessonsForCourseAsync(Guid courseId)
    {
        var lessons = await _unitOfWork.Lessons.GetLessonsByCourseIdAsync(courseId);
        return _mapper.Map<IEnumerable<LessonSummaryDto>>(lessons);
    }

    public async Task<bool> UpdateLessonAsync(Guid lessonId, LessonUpdateDto lessonDto)
    {
        var existingLesson = await _unitOfWork.Lessons.GetByIdAsync(lessonId);
        if (existingLesson == null) return false;

        _mapper.Map(lessonDto, existingLesson);

        _unitOfWork.Lessons.Update(existingLesson);
        await _unitOfWork.CompleteAsync();
        return true;
    }
}