using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sunqar.Core.Entities;
using Sunqar.Core.Entities.Interfaces;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;

namespace Sunqar.Infrastructure.Data;

// Указываем Guid как тип ключа для всех сущностей Identity
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Course> Courses { get; set; }
    public DbSet<Lesson> Lessons { get; set; }
    public DbSet<AiTaskPrompt> AiTaskPrompts { get; set; }
    public DbSet<UserProgress> UserProgresses { get; set; }
    public DbSet<UserExperienceLog> UserExperienceLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Применяем все конфигурации из сборки (если они есть)
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // **МАГИЯ №1: ГЛОБАЛЬНЫЙ ФИЛЬТР ДЛЯ МЯГКОГО УДАЛЕНИЯ**
        // Этот цикл найдет все сущности, которые реализуют ISoftDeletable
        // и автоматически добавит к ним .Where(e => !e.IsDeleted)
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
            {
                builder.Entity(entityType.ClrType)
                    .HasQueryFilter(ConvertToDeleteFilter(entityType.ClrType));
            }
        }
    }

    // Динамическое создание лямбда-выражения для фильтра
    private static LambdaExpression ConvertToDeleteFilter(Type type)
    {
        var parameter = Expression.Parameter(type, "e");
        var property = Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted));
        var notDeleted = Expression.Not(property);
        return Expression.Lambda(notDeleted, parameter);
    }


    // **МАГИЯ №2: АВТОМАТИЧЕСКОЕ УПРАВЛЕНИЕ ДАТАМИ И МЯГКИМ УДАЛЕНИЕМ**
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        OnBeforeSaveChanges();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void OnBeforeSaveChanges()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAtUtc = DateTime.UtcNow;
                    entry.Entity.IsDeleted = false;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAtUtc = DateTime.UtcNow;
                    break;
                case EntityState.Deleted:
                    // Вместо реального удаления...
                    entry.State = EntityState.Modified; // ...меняем состояние на Modified
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAtUtc = DateTime.UtcNow;
                    break;
            }
        }
    }
}