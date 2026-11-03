using System;
using System.Collections.Generic;
using System.Text;

namespace SocialNetwork.Auth.Entities.Interfaces
{
    public interface  IPasswordHasher
    {
        public string Hash(string password);
        public bool Verify(string password, string hashedPassword);
    }
}
