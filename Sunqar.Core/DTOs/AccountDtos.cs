namespace Sunqar.Core.DTOs;

public class RegisterDto
{
    public required string Email { get; set; }
    public required string Password { get; set; }
}

public class LoginDto
{
    public required string Email { get; set; }
    public required string Password { get; set; }
}

// Ответ, который мы отправляем клиенту после успешного входа
public class AuthResponseDto
{
    public required string Token { get; set; }
    public DateTime Expiration { get; set; }
    public required string Email { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();
}