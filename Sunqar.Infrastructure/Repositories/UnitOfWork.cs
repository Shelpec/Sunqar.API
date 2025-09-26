using Sunqar.Core.Interfaces;
using Sunqar.Infrastructure.Data;

namespace Sunqar.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    public ICourseRepository Courses { get; private set; }
    public ILessonRepository Lessons { get; private set; } // <-- ДОБАВЛЕНО
    public IAiTaskPromptRepository AiTaskPrompts { get; private set; } // <-- ДОБАВЛЕНО

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Courses = new CourseRepository(_context);
        Lessons = new LessonRepository(_context); // <-- ДОБАВЛЕНО
        AiTaskPrompts = new AiTaskPromptRepository(_context); // <-- ДОБАВЛЕНО
    }

    public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();
    public void Dispose() => _context.Dispose();
}