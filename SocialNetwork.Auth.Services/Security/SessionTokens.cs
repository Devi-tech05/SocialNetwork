using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Entities.Enums;

namespace SocialNetwork.Auth.Services.Security;

public static class SessionTokens
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);

    public static (Session Session, string Token) CreateSession(Guid userId, DateTime utcNow)
    {
        var token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

        var session = new Session
        {
            UserId = userId,
            TokenHash = Hash(token),
            ClientApp = ClientApp.Web,
            CreatedAt = utcNow,
            ExpiresAt = utcNow.Add(Lifetime)
        };

        return (session, token);
    }

    public static byte[] Hash(string token) => SHA256.HashData(Encoding.UTF8.GetBytes(token));
}
