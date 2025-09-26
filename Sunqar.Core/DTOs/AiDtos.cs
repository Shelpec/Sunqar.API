namespace Sunqar.Core.DTOs;

// Результат генерации задачи, который мы вернем фронтенду
public class GeneratedTaskDto
{
    public required string TaskText { get; set; }
    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;
}