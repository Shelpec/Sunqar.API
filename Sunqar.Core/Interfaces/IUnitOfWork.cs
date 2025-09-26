namespace Sunqar.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICourseRepository Courses { get; }
    // ILessonRepository Lessons { get; } // Будет добавлено в будущем
    ILessonRepository Lessons { get; } // <-- ДОБАВЛЕНО
    IAiTaskPromptRepository AiTaskPrompts { get; } // <-- ДОБАВЛЕНО
    Task<int> CompleteAsync();
}