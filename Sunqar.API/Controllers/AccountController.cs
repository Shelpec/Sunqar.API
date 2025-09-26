using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sunqar.Core.DTOs;
using Sunqar.Core.Entities;
using Sunqar.Core.Interfaces;
using System.IdentityModel.Tokens.Jwt;

namespace Sunqar.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AccountController> _logger;

    public AccountController(UserManager<ApplicationUser> userManager, ITokenService tokenService, ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterDto registerDto)
    {
        // Проверяем, не занят ли email
        if (await _userManager.Users.AnyAsync(u => u.Email == registerDto.Email))
        {
            return BadRequest("This email address is already taken.");
        }

        var user = new ApplicationUser
        {
            Email = registerDto.Email,
            UserName = registerDto.Email // Используем email как UserName для простоты
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        // Присваиваем новому пользователю роль "User" по умолчанию
        await _userManager.AddToRoleAsync(user, "User");

        _logger.LogInformation("New user registered: {Email}", user.Email);

        // Возвращаем DTO с токеном и информацией о пользователе
        return Ok(await CreateAuthResponseDto(user));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);

        // Безопасность: не уточняем, что именно неверно - email или пароль
        if (user == null || !await _userManager.CheckPasswordAsync(user, loginDto.Password))
        {
            return Unauthorized("Invalid email or password.");
        }

        _logger.LogInformation("User logged in: {Email}", user.Email);

        return Ok(await CreateAuthResponseDto(user));
    }

    // Вспомогательный приватный метод для создания ответа, чтобы избежать дублирования кода
    private async Task<AuthResponseDto> CreateAuthResponseDto(ApplicationUser user)
    {
        var token = await _tokenService.CreateTokenAsync(user);
        var roles = await _userManager.GetRolesAsync(user);

        // Находим срок действия токена из его payload
        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.ReadJwtToken(token);
        var expiration = securityToken.ValidTo;

        return new AuthResponseDto
        {
            Token = token,
            Expiration = expiration,
            Email = user.Email,
            Roles = roles
        };
    }
}