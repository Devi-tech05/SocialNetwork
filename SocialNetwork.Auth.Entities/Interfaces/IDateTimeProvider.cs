using System;
using System.Collections.Generic;
using System.Text;

namespace SocialNetwork.Auth.Entities.Interfaces
{
    public interface  IDateTimeProvider
    {
        public DateTime UtcNow { get; }
    }
}
