namespace Sunqar.Core.Entities;

public class AiTaskPrompt : BaseEntity
{
    public string PromptText { get; set; }
    public string? ParametersJson { get; set; }

    public Guid LessonId { get; set; }
    public Lesson Lesson { get; set; }
}