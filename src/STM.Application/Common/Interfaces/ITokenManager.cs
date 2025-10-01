using STM.Domain.Entities;

namespace STM.Application.Common.Interfaces;

public interface ITokenManager
{
    string GenerateToken(User user, IEnumerable<string> roles);
    string GenerateRefreshToken();
}
