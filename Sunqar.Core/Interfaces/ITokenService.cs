using Sunqar.Core.Entities;

namespace Sunqar.Core.Interfaces;

public interface ITokenService
{
    Task<string> CreateTokenAsync(ApplicationUser user);
}