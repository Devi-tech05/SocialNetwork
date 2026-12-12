using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Entities.Enums;

namespace SocialNetwork.Auth.Services.Security;

public static class SessionTokens
{
    public static (Session Session, string Token) CreateSession(Guid userId, DateTime utcNow, TimeSpan lifetime)
    {
        var token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

        var session = new Session
        {
            UserId = userId,
            TokenHash = Hash(token),
            ClientApp = ClientApp.Web,
            CreatedAt = utcNow,
            ExpiresAt = utcNow.Add(lifetime)
        };

        return (session, token);
    }

    public static byte[] Hash(string token) => SHA256.HashData(Encoding.UTF8.GetBytes(token));
}
