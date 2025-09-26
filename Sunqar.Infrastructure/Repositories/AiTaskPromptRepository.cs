using Microsoft.EntityFrameworkCore;
using Sunqar.Core.Entities;
using Sunqar.Core.Interfaces;
using Sunqar.Infrastructure.Data;

namespace Sunqar.Infrastructure.Repositories;

public class AiTaskPromptRepository : GenericRepository<AiTaskPrompt>, IAiTaskPromptRepository
{
    public AiTaskPromptRepository(ApplicationDbContext context) : base(context) { }

    public async Task<AiTaskPrompt?> GetByLessonIdAsync(Guid lessonId)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.LessonId == lessonId);
    }
}