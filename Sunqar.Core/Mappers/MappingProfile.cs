using AutoMapper;
using Sunqar.Core.DTOs;
using Sunqar.Core.Entities;

namespace Sunqar.Core.Mappers;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ... маппинги для Course ...
        CreateMap<Course, CourseViewDto>()
            .ForMember(dest => dest.LessonCount, opt => opt.MapFrom(src => src.Lessons.Count));
        CreateMap<Course, CourseDetailsDto>();
        CreateMap<CourseCreateDto, Course>();
        CreateMap<CourseUpdateDto, Course>();

        // <-- ДОБАВЛЕНО: Маппинги для Lesson -->
        CreateMap<Lesson, LessonSummaryDto>();
        CreateMap<Lesson, LessonDetailsDto>();
        CreateMap<LessonCreateDto, Lesson>();
        CreateMap<LessonUpdateDto, Lesson>();

        // <-- ДОБАВЛЕНО: Маппинги для AiTaskPrompt -->
        CreateMap<AiTaskPrompt, AiTaskPromptViewDto>();
        CreateMap<AiTaskPromptUpsertDto, AiTaskPrompt>();


    }
}