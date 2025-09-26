using Sunqar.Core.DTOs;

namespace Sunqar.Core.Interfaces;

public interface IAiTaskPromptService
{
    Task<AiTaskPromptViewDto?> GetPromptForLessonAsync(Guid lessonId);

    // "Upsert" - создает промпт, если его нет, или обновляет, если он есть.
    // Идеально для связи "один-к-одному".
    Task<AiTaskPromptViewDto> CreateOrUpdatePromptForLessonAsync(Guid lessonId, AiTaskPromptUpsertDto promptDto);

    Task<bool> DeletePromptForLessonAsync(Guid lessonId);
}