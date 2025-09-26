using Microsoft.EntityFrameworkCore;
using Sunqar.Core.Entities;
using Sunqar.Core.Interfaces;
using Sunqar.Infrastructure.Data;

namespace Sunqar.Infrastructure.Repositories;

public class LessonRepository : GenericRepository<Lesson>, ILessonRepository
{
    public LessonRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Lesson>> GetLessonsByCourseIdAsync(Guid courseId)
    {
        return await _dbSet
            .Where(l => l.CourseId == courseId)
            .OrderBy(l => l.Order) // Уроки всегда должны быть упорядочены
            .AsNoTracking()
            .ToListAsync();
    }
}