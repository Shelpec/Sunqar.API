// Sunqar.Infrastructure/Data/DataSeeder.cs
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Sunqar.Core.Entities;

namespace Sunqar.Infrastructure.Data;

public class DataSeeder
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(RoleManager<IdentityRole<Guid>> roleManager, ILogger<DataSeeder> logger)
    {
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        await SeedRolesAsync();
        // В будущем здесь можно будет создать первого модератора
    }

    private async Task SeedRolesAsync()
    {
        _logger.LogInformation("Seeding roles...");

        string[] roleNames = { "Moderator", "User" };
        foreach (var roleName in roleNames)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
                _logger.LogInformation("Role '{RoleName}' created.", roleName);
            }
        }
    }
}