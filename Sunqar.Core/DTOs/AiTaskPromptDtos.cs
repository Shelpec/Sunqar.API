namespace Sunqar.Core.DTOs;

// Для отображения существующего промпта
public class AiTaskPromptViewDto
{
    public Guid Id { get; set; }
    public string PromptText { get; set; }
    public string? ParametersJson { get; set; }
    public Guid LessonId { get; set; }
}

// Для создания или обновления промпта. Один DTO для обеих операций, т.к. поля одинаковые.
public class AiTaskPromptUpsertDto
{
    public required string PromptText { get; set; }
    public string? ParametersJson { get; set; }
}