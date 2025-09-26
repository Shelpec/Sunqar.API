using Sunqar.Core.Enums;

namespace Sunqar.Core.Entities;

public class UserExperienceLog : BaseEntity
{
    // Id и таймстампы приходят из BaseEntity
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; }

    public int PointsAwarded { get; set; }
    public ExperienceSourceType SourceType { get; set; }
    public Guid SourceId { get; set; } // Id урока, задачи и т.д. теперь Guid
    public string Description { get; set; }
}