namespace Sunqar.Core.Entities;

public class Course : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public bool IsPublished { get; set; }
    // Поля CreatedAt и UpdatedAt ушли в BaseEntity

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}