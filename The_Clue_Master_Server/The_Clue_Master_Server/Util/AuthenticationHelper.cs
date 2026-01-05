using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace The_Clue_Master_Server
{
    class AuthenticationHandler
    {
        public static Dictionary<string, Authentication> AuthenticationTokens { get; private set; } = new Dictionary<string, Authentication>();
        private static Dictionary<string, Authentication> userCheckUp = new Dictionary<string, Authentication>();
        public static void InitializeAuthentications()
        {
            var authenticationsList = MongoCRUD.LoadAllRecords<Authentication>(Constants.AUTHENTICATION_TOKENS_Table);
            foreach (var authentication in authenticationsList)
            {
                if (authentication.Exp <= DateTime.Now)
                    break;
                if (AuthenticationTokens.ContainsKey(authentication.AuthenticationToken))
                    continue;
                if (userCheckUp.ContainsKey(authentication.Username))
                {
                    if (userCheckUp[authentication.Username].Iat > authentication.Iat)
                        continue;
                    userCheckUp.Remove(authentication.Username);

                }
                userCheckUp.Add(authentication.Username, authentication);

            }
            foreach (var KVP in userCheckUp)
            {
                if (AuthenticationTokens.ContainsKey(KVP.Value.AuthenticationToken))
                    continue;
                AuthenticationTokens.Add(KVP.Value.AuthenticationToken, KVP.Value);
            }
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            userCheckUp.Clear();
            MongoCRUD.DeleteAllRecords<Authentication>(Constants.AUTHENTICATION_TOKENS_Table);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e) => DumpAuthentications();

        public static void DumpAuthentications()
        {
            Console.WriteLine("Dumping");
            List<Authentication> list = new List<Authentication>();
            foreach (var authentication in AuthenticationTokens)
            {
                list.Add(authentication.Value);
            }
            MongoCRUD.DumpList(Constants.AUTHENTICATION_TOKENS_Table, list);
        }

        private static void InsertANewToken(Authentication _newAuthentication) => AuthenticationTokens.Add(_newAuthentication.AuthenticationToken, _newAuthentication);

        public static void RemoveAToken(string _authenticationToken)
        {
            if (_authenticationToken == string.Empty)
                return;
            if (!AuthenticationTokens.ContainsKey(_authenticationToken))
                return;
            AuthenticationTokens.Remove(_authenticationToken);

        }
        public static string GetAccessToken(string _username)
        {
            string _newToken;
            while (true)
            {
                _newToken = GenerateNewToken();
                if (!AuthenticationTokens.ContainsKey(_newToken))
                    break;
            }
            var newAuthenticationToken = new Authentication(_newToken, _username);
            InsertANewToken(newAuthenticationToken);
            return _newToken;
        }
        private static string GenerateNewToken()
        {
            using (RNGCryptoServiceProvider rngCryptoServiceProvider = new RNGCryptoServiceProvider())
            {
                byte[] randomBytes = new byte[Constants.AUTHENTICATION_TOKEN_LENGTH];
                rngCryptoServiceProvider.GetBytes(randomBytes);

                // Convert the random bytes to a hexadecimal string
                StringBuilder sb = new StringBuilder();
                foreach (byte b in randomBytes)
                {
                    sb.Append(b.ToString("X2"));
                }

                return sb.ToString();
            }
        }
        public static bool ValidateToken(string _token)
        {
            if (!AuthenticationTokens.ContainsKey(_token))
            {
                return false;
            }
            var authentication = AuthenticationTokens[_token];
            var currentDate = DateTime.Now;
            if (authentication.Exp <= currentDate)
            {
                AuthenticationTokens.Remove(_token);
                return false;
            }

            return true;
        }
        /// <summary>
        /// This Function only gets called after validate has been called
        /// </summary>
        /// <param name="_authToken"></param>
        /// <returns></returns>
        public static string GetUsernameWithToken(string _authToken)
        {
            var _username = AuthenticationTokens[_authToken].Username;
            AuthenticationTokens.Remove(_authToken);
            return _username;
        }
    }
}
