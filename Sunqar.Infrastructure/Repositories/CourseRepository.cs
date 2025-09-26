// Sunqar.Infrastructure/Repositories/CourseRepository.cs
using Microsoft.EntityFrameworkCore;
using Sunqar.Core.Entities;
using Sunqar.Core.Interfaces;
using Sunqar.Infrastructure.Data;

namespace Sunqar.Infrastructure.Repositories;

public class CourseRepository : GenericRepository<Course>, ICourseRepository
{
    public CourseRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Course>> GetAllPublishedAsync()
    {
        return await _dbSet
            .Where(c => c.IsPublished)
            .Include(c => c.Lessons)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Course?> GetByIdWithLessonsAsync(Guid id)
    {
        return await _dbSet
            .Include(c => c.Lessons.OrderBy(l => l.Order))
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}