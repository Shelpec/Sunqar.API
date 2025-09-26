using Sunqar.Core.Enums;

namespace Sunqar.Core.Entities;

public class UserProgress : BaseEntity
{
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; }

    public Guid LessonId { get; set; }
    public Lesson Lesson { get; set; }

    public CompletionStatus Status { get; set; } = CompletionStatus.NotStarted;
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
}