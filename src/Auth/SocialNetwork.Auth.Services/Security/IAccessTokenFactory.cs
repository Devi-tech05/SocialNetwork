using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Services.Models;

namespace SocialNetwork.Auth.Services.Security;

public interface IAccessTokenFactory
{
    AccessToken Create(User user, IEnumerable<string> roleNames);
}
