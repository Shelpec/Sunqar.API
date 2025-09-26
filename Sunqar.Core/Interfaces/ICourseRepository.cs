// Sunqar.Core/Interfaces/ICourseRepository.cs
using Sunqar.Core.Entities;

namespace Sunqar.Core.Interfaces;

public interface ICourseRepository : IGenericRepository<Course>
{
    // Сюда можно добавлять специфичные для курсов методы
    Task<Course?> GetByIdWithLessonsAsync(Guid id);
    Task<IReadOnlyList<Course>> GetAllPublishedAsync();
}