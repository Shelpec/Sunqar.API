using AutoMapper;
using Sunqar.Core.DTOs;
using Sunqar.Core.Entities;
using Sunqar.Core.Interfaces;

namespace Sunqar.Core.Services;

public class CourseService : ICourseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CourseService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CourseViewDto> CreateCourseAsync(CourseCreateDto courseDto)
    {
        var course = _mapper.Map<Course>(courseDto);
        await _unitOfWork.Courses.AddAsync(course);
        await _unitOfWork.CompleteAsync();
        return _mapper.Map<CourseViewDto>(course);
    }

    public async Task<bool> DeleteCourseAsync(Guid id)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(id);
        if (course == null) return false;

        _unitOfWork.Courses.Remove(course); // DbContext перехватит это и сделает Soft Delete
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<IEnumerable<CourseViewDto>> GetAllPublishedCoursesAsync()
    {
        var courses = await _unitOfWork.Courses.GetAllPublishedAsync();
        return _mapper.Map<IEnumerable<CourseViewDto>>(courses);
    }

    public async Task<CourseDetailsDto?> GetCourseDetailsByIdAsync(Guid id)
    {
        var course = await _unitOfWork.Courses.GetByIdWithLessonsAsync(id);
        return _mapper.Map<CourseDetailsDto>(course);
    }

    public async Task<bool> UpdateCourseAsync(Guid id, CourseUpdateDto courseDto)
    {
        var existingCourse = await _unitOfWork.Courses.GetByIdAsync(id);
        if (existingCourse == null) return false;

        // AutoMapper обновляет существующий объект
        _mapper.Map(courseDto, existingCourse);

        _unitOfWork.Courses.Update(existingCourse);
        await _unitOfWork.CompleteAsync();
        return true;
    }
}