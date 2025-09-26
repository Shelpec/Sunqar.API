namespace Sunqar.Core.DTOs;

// Для отображения списка курсов
public class CourseViewDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public int LessonCount { get; set; }
}

// Для отображения детальной информации о курсе
public class CourseDetailsDto : CourseViewDto
{
    public ICollection<LessonSummaryDto> Lessons { get; set; } = new List<LessonSummaryDto>();
}

// Для отображения уроков внутри курса
public class LessonSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public int Order { get; set; }
}

// Для создания нового курса
public class CourseCreateDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public bool IsPublished { get; set; } = false; // По умолчанию не опубликован
}

// Для обновления существующего курса
public class CourseUpdateDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public bool IsPublished { get; set; }
}