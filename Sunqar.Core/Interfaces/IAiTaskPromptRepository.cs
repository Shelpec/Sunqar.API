using Sunqar.Core.Entities;

namespace Sunqar.Core.Interfaces;

public interface IAiTaskPromptRepository : IGenericRepository<AiTaskPrompt>
{
    // Получает промпт, связанный с конкретным уроком
    Task<AiTaskPrompt?> GetByLessonIdAsync(Guid lessonId);
}