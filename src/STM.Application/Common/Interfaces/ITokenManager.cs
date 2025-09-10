using STM.Domain.Entities;

namespace STM.Application.Common.Interfaces;

public interface ITokenManager
{
    string GenerateToken(User user);
    string GenerateRefreshToken();
}