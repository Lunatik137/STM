using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using STM.Application.Common.Interfaces;
using STM.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace STM.Infrastructure.Identity;

public class TokenManager : ITokenManager
{
    private readonly IOptions<JwtOptions> _jwtOptions;

    public TokenManager(IOptions<JwtOptions> jwtOptions)
    {
        _jwtOptions = jwtOptions;
    }

    public string GenerateToken(User user, IEnumerable<string> roles)
    {
        var key = Encoding.UTF8.GetBytes(_jwtOptions.Value.Secret);
        var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
    {
        new(JwtRegisteredClaimNames.Jti, Guid.CreateVersion7().ToString()),
        new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Name, user.Username ?? user.Email ?? user.Id.ToString()),
    };

        foreach (var r in roles)
        {
            if (!string.IsNullOrWhiteSpace(r))
                claims.Add(new Claim(ClaimTypes.Role, r));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _jwtOptions.Value.Issuer,       
            Audience = _jwtOptions.Value.Audience,    
            Expires = DateTime.UtcNow.AddMinutes(_jwtOptions.Value.ExpireInMinutes),
            SigningCredentials = creds
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(tokenDescriptor);
        return handler.WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }
}
