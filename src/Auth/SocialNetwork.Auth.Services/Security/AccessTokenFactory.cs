using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SocialNetwork.Auth.Contracts.Authentication;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Services.Models;

namespace SocialNetwork.Auth.Services.Security;

public sealed class AccessTokenFactory(IOptions<JwtOptions> options, TimeProvider timeProvider) : IAccessTokenFactory
{
    public AccessToken Create(User user, IEnumerable<string> roleNames)
    {
        var jwt = options.Value;
        var timeNow = timeProvider.GetUtcNow().UtcDateTime;
        var expiresAt = timeNow.Add(jwt.AccessTokenLifetime);

        var claims = new List<Claim>
        {
            new(AuthClaimNames.Subject, user.Id.ToString()),
            new(AuthClaimNames.Email, user.Email)
        };

        claims.AddRange(roleNames.Select(role => new Claim(AuthClaimNames.Role, role)));

        if (user.MustChangePassword)
        {
            claims.Add(new Claim(AuthClaimNames.MustChangePassword, "true"));
        }

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = timeNow,
            NotBefore = timeNow,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)), SecurityAlgorithms.HmacSha256)
        });

        return new AccessToken(token, expiresAt);
    }
}
