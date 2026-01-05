using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace The_Clue_Master_Server
{
    class User
    {
        [BsonId]
        public Guid Id { get; set; }
        public string Username { get; set; }

        public string Password { get; set; }

        public string Email { get; set; }

        public UserReport UserReport { get; set; }
        public string AuthenticationToken { get; set; } = string.Empty;

        public bool IsMarkedForDeletion { get; set; } = false;
    }

    class UserReport
    {
        public int NameReport { get; set; }

        public int LanguageReport { get; set; }
    }

    class Authentication
    {
        [BsonId]
        public Guid Id { get; set; }
        public DateTime Iat { get; set; }
        public DateTime Exp { get; set; }
        public string AuthenticationToken { get; set; }
        public string Username { get; set; }

        public Authentication(string _authenticationToken, string username)
        {
            AuthenticationToken = _authenticationToken;
            Iat = DateTime.Now;
            Exp = DateTime.Now.AddDays(7);
            Username = username;
        }
    }
}
