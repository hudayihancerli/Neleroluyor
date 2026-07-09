using NelerOluyor.Models.Entities;

namespace NelerOluyor.Backend.Services;

public interface ITokenService
{
    string GenerateToken(User user);
    string GenerateRefreshToken();
}
