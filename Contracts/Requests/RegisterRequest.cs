using System;
using System.Collections.Generic;
using System.Text;

namespace SocialNewtork.Auth.Contracts.Requests
{
    public sealed record RegisterRequest
    {
        public string Email;
        public string FirstName;
        public string LastName;
        public string Password;
        public string ConfirmPassword;

    }
}
