using Microsoft.AspNetCore.Identity;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Entities.Interfaces;

namespace SocialNetwork.Auth.Services.Security;

public sealed class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(null!, password);

    public bool Verify(string password, string hashedPassword) =>
        _hasher.VerifyHashedPassword(null!, hashedPassword, password) != PasswordVerificationResult.Failed;
}
