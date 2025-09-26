using Microsoft.AspNetCore.Identity;

namespace Sunqar.Core.Entities;

// Указываем, что ключи для User, Role и т.д. будут Guid
public class ApplicationUser : IdentityUser<Guid>
{
    public int ExperiencePoints { get; set; } = 0;
    public int Level { get; set; } = 1;

    public ICollection<UserProgress> ProgressRecords { get; set; } = new List<UserProgress>();
    public ICollection<UserExperienceLog> ExperienceLogs { get; set; } = new List<UserExperienceLog>();
}