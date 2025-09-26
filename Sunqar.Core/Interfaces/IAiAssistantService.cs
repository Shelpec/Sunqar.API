using Sunqar.Core.DTOs;

namespace Sunqar.Core.Interfaces;

public interface IAiAssistantService
{
    /// <summary>
    /// Генерирует практическую задачу для указанного урока.
    /// </summary>
    /// <param name="lessonId">ID урока, для которого нужна задача.</param>
    /// <returns>DTO с текстом сгенерированной задачи.</returns>
    Task<GeneratedTaskDto> GenerateTaskForLessonAsync(Guid lessonId);

    // В будущем здесь появятся другие методы:
    // Task<CodeCheckResultDto> CheckUserCodeAsync(Guid lessonId, string userCode);
}