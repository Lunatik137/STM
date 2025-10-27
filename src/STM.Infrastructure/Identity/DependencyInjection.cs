using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using STM.Application.Common;
using STM.Application.Common.Interfaces;
using ZiggyCreatures.Caching.Fusion;

namespace STM.Infrastructure.Identity;

internal static class DependencyInjection
{
    internal static IServiceCollection AddIdentityServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(IdentityConstants.ExternalScheme)
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddGoogle(options =>
            {
                options.ClientId = configuration["Authentication:Google:ClientId"]!;
                options.ClientSecret = configuration["Authentication:Google:ClientSecret"]!;
                options.Scope.Add("email");
                options.Scope.Add("profile");
            })
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"] ??
                        throw new InvalidOperationException("Invalid Jwt secret"))),
                    ValidIssuers = configuration["Jwt:Issuer"]?.Split(","),
                    ValidAudiences = configuration["Jwt:Audience"]?.Split(","),

                    NameClaimType = ClaimTypes.NameIdentifier
                };

                options.Events = new JwtBearerEvents
                {

                    
                    OnMessageReceived = ctx =>
                    {
                        var path = ctx.HttpContext.Request.Path;
                        if ((path.StartsWithSegments("/notifications") || path.StartsWithSegments("/chat")) &&
                            string.IsNullOrEmpty(ctx.Token) &&
                            ctx.Request.Query.TryGetValue("access_token", out var t))
                        {
                            ctx.Token = t;
                        }

                        return Task.CompletedTask;
                    },

                    OnTokenValidated = async context =>
                    {
                        
                        var jti = context.Principal?.FindFirst("jti")?.Value;
                        var cache = context.HttpContext.RequestServices.GetRequiredService<IFusionCache>();

                        var value = await cache.GetOrDefaultAsync(
                            $"{CacheKey.AccessToken}:blacklisted:{jti}",
                            string.Empty);
                        if (!string.IsNullOrEmpty(value))
                        {
                            context.Fail("Token is blacklisted");
                        }
                    }
                };
           
            });

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.Jwt));
        services.AddSingleton<ITokenManager, TokenManager>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
