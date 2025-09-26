namespace Sunqar.Core.Entities;

public class Lesson : BaseEntity
{
    public string Title { get; set; }
    public int Order { get; set; }
    public string VideoUrl { get; set; }
    public string TheoryText { get; set; }

    public Guid CourseId { get; set; }
    public Course Course { get; set; }

    public AiTaskPrompt? AiTaskPrompt { get; set; }
    public ICollection<UserProgress> UserProgresses { get; set; } = new List<UserProgress>();
}