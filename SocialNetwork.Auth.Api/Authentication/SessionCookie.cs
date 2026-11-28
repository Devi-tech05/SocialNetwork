namespace SocialNetwork.Auth.Api.Authentication;

public static class SessionCookie
{
    public const string Name = "sn_session";

    private const string BearerPrefix = "Bearer ";

    public static void Append(HttpResponse response, string token, DateTime expiresAt)
    {
        response.Cookies.Append(Name, token, Options(expiresAt));
    }

    public static void Delete(HttpResponse response)
    {
        response.Cookies.Delete(Name, Options(expiresAt: null));
    }

    public static string? Read(HttpRequest request)
    {
        if (request.Cookies.TryGetValue(Name, out var token) && !string.IsNullOrEmpty(token))
        {
            return token;
        }

        var header = request.Headers.Authorization.ToString();

        return header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase)
            ? header[BearerPrefix.Length..].Trim()
            : null;
    }

    private static CookieOptions Options(DateTime? expiresAt) => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Lax,
        Path = "/",
        Expires = expiresAt
    };
}
