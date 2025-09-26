using Sunqar.Core.Entities;

namespace Sunqar.Core.Interfaces;

public interface ILessonRepository : IGenericRepository<Lesson>
{
    // Специфичный метод для получения всех уроков конкретного курса
    Task<IReadOnlyList<Lesson>> GetLessonsByCourseIdAsync(Guid courseId);
}